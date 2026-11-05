using System.Collections.Generic;
using NUnit.Framework;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

public class FloorGenerateManager : MonoBehaviour
{
    [Header("Карта")]
    public int mapWidth = 100;
    public int mapHeight = 60;

    [Header("Листья")]
    public int minLeafSideSize = 10;
    public int maxLeafSideSize = 25;
    [UnityEngine.Range(0f, 1f)] 
    public float splitChance = 0.75f;
    
    private Room StartRoom;
    private Room EndRoom;
    
    [Header("Зона этажа")]
    public Zones currentZone;
    public ZoneCatalog zoneCatalog;
    

    [Header("Комнаты")]
    [Space(10)]
    [Header("Комнаты Старта и выхода")]
    public int SpecialRoomSizeX = 12;
    public int SpecialRoomSizeY = 12;
    public RoomConfig startRoomConfig;
    public RoomConfig endRoomConfig;
    
    [Space(10)]
    [Tooltip("Точное количество комнат на уровне. Все комнаты связаны друг с другом через общие стены")]
    [FormerlySerializedAs("maxRoomCount")]
    [Min(1)]
    public int roomCount = 3;
    [Tooltip("Сколько раз один и тот же конфиг комнаты может встретиться на этаже")]
    [Min(1)]
    public int maxSameRoomTypeCount = 2;
    [Tooltip("Минимальная длина общей стены между соседними комнатами (место для двери)")]
    public int minSharedWallBetweenRooms = 3;
    [Tooltip("Сколько раз пробовать собрать связные комнаты, если не получилось с первого раза")]
    public int maxGenerationAttempts = 50;

    [Header("Площадь этажа (суммарная площадь всех комнат)")]
    [Tooltip("Минимальная площадь этажа. 0 — без ограничения")]
    public int MIN_FLOOR_SQUARE;
    [Tooltip("Максимальная площадь этажа. 0 — без ограничения")]
    public int MAX_FLOOR_SQUARE;
    // [ShowInInspector, ReadOnly]
    // public long CurrentFloorSquare => GetTotalArea();

    [Header("Объединение листьев в комнаты")]
    [Tooltip("Шанс, что комната вырастет за счёт соседних листьев")]
    [UnityEngine.Range(0f, 1f)]
    public float mergeChance = 0.4f;
    [Tooltip("Максимум листьев в одной комнате")]
    public int maxLeavesPerRoom = 3;
    [Tooltip("Минимальная длина общей стены, чтобы листья могли слиться (касание углом не считается)")]
    public int minSharedWallToMerge = 3;

    [Header("Seed")]
    public int seed = 0;
    public bool randomSeed = true;

    [Header("Отладка")]
    
    public float specialRoomsEdgeZone = 0.25f;

    public Leaf Root { get; private set; }
    public List<Leaf> Leaves { get; private set; } = new List<Leaf>();
    public List<Room> Rooms { get; private set; } = new List<Room>();
    
    private readonly List<(Vector2Int, Vector2Int)> _roomWalls = new List<(Vector2Int, Vector2Int)>();

    // Граф соседства листьев: считается один раз перед всеми попытками
    private Dictionary<Leaf, List<Leaf>> _adjacency;
    
//     
// #if UNITY_EDITOR
//     private Vector3 GetRoomLabelPos(Room room)
//     {
//         Leaf best = room.Leaves[0];
//         foreach (var leaf in room.Leaves)
//         {
//             if (AreaOf(leaf) > AreaOf(best))
//                 best = leaf;
//         }
//
//         var r = best.Rect;
//         return transform.position + new Vector3(r.x + r.width / 2f, r.y + r.height / 2f, 0);
//     }
// #endif
    [Button]
    public void GenerateFloor()
    {
        if (randomSeed) 
            seed = System.Environment.TickCount;
        
        var rng = new System.Random(seed);
        
        BSPGenerator(rng); // Построение сетки
        
        BuildConnectedRooms(rng); //Построение комнат
        
        AddStartAndEndRooms(rng); //Построение комнат спавна и конца
        
        GenerateWalls();// построение стен
        
        DeleteConnectingWalls();// даление стен между комнатами если они соединяются
    }
    
    
    private void DeleteConnectingWalls()
    {
        var all = new List<Room>(Rooms);
        if (StartRoom != null) all.Add(StartRoom);
        if (EndRoom != null) all.Add(EndRoom);

        // Нет конфига (старт/выход) = не лимитирована
        bool IsLimited(Room r) => r.RoomConfig != null && r.RoomConfig.Islimited;

        for (int i = 0; i < all.Count; i++)
        {
            for (int j = i + 1; j < all.Count; j++)
            {
                Room a = all[i];
                Room b = all[j];

                // Islimited включён хотя бы у одной комнаты — стену не трогаем
                if (IsLimited(a) || IsLimited(b))
                    continue;

                // Сначала собираем общие участки, потом вырезаем
                var shared = new List<(Vector2Int start, Vector2Int end)>();

                foreach (var wa in a.Walls)
                foreach (var wb in b.Walls)
                    if (TryGetWallOverlap(wa, wb, out var s, out var e))
                        shared.Add((s, e));

                foreach (var (s, e) in shared)
                {
                    a.CutWalls(s, e);
                    b.CutWalls(s, e);
                }
            }
        }
    }

private static int SegLength((Vector2Int start, Vector2Int end) seg)
{
    return Mathf.Abs(seg.end.x - seg.start.x) + Mathf.Abs(seg.end.y - seg.start.y);
}

// Участок шириной width по центру отрезка (если отрезок короче — весь отрезок)
private static (Vector2Int start, Vector2Int end) MakeDoor(Vector2Int start, Vector2Int end, int width)
{
    bool horizontal = start.y == end.y;
    int from = horizontal ? start.x : start.y;
    int to = horizontal ? end.x : end.y;

    int len = to - from;
    int w = Mathf.Clamp(width, 1, len);
    int doorFrom = from + (len - w) / 2;
    int doorTo = doorFrom + w;

    return horizontal
        ? (new Vector2Int(doorFrom, start.y), new Vector2Int(doorTo, start.y))
        : (new Vector2Int(start.x, doorFrom), new Vector2Int(start.x, doorTo));
}
    
    private void GenerateWalls()
    {
        foreach (var room in Rooms)
            room.BuildWalls();

        StartRoom?.BuildWalls();
        EndRoom?.BuildWalls();
    }
    
    private bool AddStartAndEndRooms(System.Random rng)
{
    StartRoom = null;
    EndRoom = null;

    if (Rooms.Count == 0)
        return false;

    int w = Mathf.Max(1, SpecialRoomSizeX);
    int h = Mathf.Max(1, SpecialRoomSizeY);

    var leftCandidates = GetSideCandidates(w, h, true);
    var rightCandidates = GetSideCandidates(w, h, false);

    if (leftCandidates.Count == 0 || rightCandidates.Count == 0)
        return false;

    // Слева берём самые левые варианты, справа — самые правые
    int minX = int.MaxValue;
    foreach (var r in leftCandidates)
        minX = Mathf.Min(minX, r.xMin);
    leftCandidates.RemoveAll(r => r.xMin != minX);

    int maxX = int.MinValue;
    foreach (var r in rightCandidates)
        maxX = Mathf.Max(maxX, r.xMax);
    rightCandidates.RemoveAll(r => r.xMax != maxX);

    RectInt leftRect = leftCandidates[rng.Next(leftCandidates.Count)];

    // На случай маленького этажа: правая комната не должна пересекаться с левой
    rightCandidates.RemoveAll(r => RectsOverlap(r, leftRect));
    if (rightCandidates.Count == 0)
        return false;

    RectInt rightRect = rightCandidates[rng.Next(rightCandidates.Count)];

    // Случайно решаем, где старт, а где выход
    bool startIsLeft = rng.Next(2) == 0;
    RectInt startRect = startIsLeft ? leftRect : rightRect;
    RectInt endRect = startIsLeft ? rightRect : leftRect;

    StartRoom = new Room(startRect, startRoomConfig);

    EndRoom = new Room(endRect, endRoomConfig);

    return true;
}

// Варианты прямоугольников w×h, примыкающих к листьям комнат слева или справа.
// Общая стена с листом не короче minSharedWallBetweenRooms (место для двери).
private List<RectInt> GetSideCandidates(int w, int h, bool left)
{
    var result = new HashSet<RectInt>();
    int minShared = Mathf.Max(1, minSharedWallBetweenRooms);

    foreach (var room in Rooms)
    {
        foreach (var leaf in room.Leaves)
        {
            int x = left ? leaf.xMin - w : leaf.xMax;

            // Скользим по вертикали так, чтобы общая стена была >= minShared
            int yFrom = leaf.yMin - h + minShared;
            int yTo = leaf.yMax - minShared;

            for (int y = yFrom; y <= yTo; y++)
                TryAddCandidate(result, new RectInt(x, y, w, h)); // отсекает пересечения с комнатами
        }
    }

    return new List<RectInt>(result);
}

    // Общий участок двух осевых отрезков, лежащих на одной линии
    private static bool TryGetWallOverlap(
        (Vector2Int start, Vector2Int end) a,
        (Vector2Int start, Vector2Int end) b,
        out Vector2Int start, out Vector2Int end)
    {
        start = end = default;

        bool aH = a.start.y == a.end.y;
        bool bH = b.start.y == b.end.y;
        if (aH != bH) return false;

        int aFixed = aH ? a.start.y : a.start.x;
        int bFixed = bH ? b.start.y : b.start.x;
        if (aFixed != bFixed) return false;

        int aFrom = aH ? a.start.x : a.start.y;
        int aTo   = aH ? a.end.x   : a.end.y;
        int bFrom = bH ? b.start.x : b.start.y;
        int bTo   = bH ? b.end.x   : b.end.y;

        int lo = Mathf.Max(aFrom, bFrom);
        int hi = Mathf.Min(aTo, bTo);
        if (lo >= hi) return false; // касание точкой или нет пересечения

        start = aH ? new Vector2Int(lo, aFixed) : new Vector2Int(aFixed, lo);
        end   = aH ? new Vector2Int(hi, aFixed) : new Vector2Int(aFixed, hi);
        return true;
    }

    // private void GenerateWalls()
    // {
    //     foreach (var room in Rooms)
    //         room.BuildWalls();
    //     StartRoom?.BuildWalls();
    //     EndRoom?.BuildWalls();
    // }
    
    private static bool RectsOverlap(RectInt a, RectInt b)
    {
        return a.xMin < b.xMax && a.xMax > b.xMin && a.yMin < b.yMax && a.yMax > b.yMin;
    }

    public void BSPGenerator(System.Random rng)
    {
        Root = new Leaf(new RectInt(0, 0, mapWidth, mapHeight));
        
        var all = new List<Leaf> { Root };

        bool didSplit = true;
        while (didSplit)
        {
            didSplit = false;
            
            foreach (var leaf in all.ToArray())
            {
                if (!leaf.IsLeaf) continue;
                
                bool tooBig = leaf.Rect.width > maxLeafSideSize || leaf.Rect.height > maxLeafSideSize;
                if (tooBig || rng.NextDouble() < splitChance)
                {
                    if (leaf.Split(minLeafSideSize, rng))
                    {
                        all.Add(leaf.LeftLeaf);
                        all.Add(leaf.RightLeaf);
                        didSplit = true;
                    }
                }
            }
        }
        
        Leaves = all.FindAll(l => l.IsLeaf);
    }

    // ------------------------------------------------ Площадь

    private static int AreaOf(Leaf leaf) => leaf.Rect.width * leaf.Rect.height;

    // private int GetTotalArea()
    // {
    //     int total = 0;
    //     foreach (var room in Rooms)
    //     {
    //         foreach (var leaf in room.Leaves)
    //             total += AreaOf(leaf);
    //     }
    //
    //     return total;
    // }

    // Границы площади этажа с учётом того, что 0 означает «без ограничения»


    // ------------------------------------------------ Связные комнаты

    // Граф соседства листьев: считается один раз перед всеми попытками
    private void BuildAdjacency()
    {
        _adjacency = new Dictionary<Leaf, List<Leaf>>(Leaves.Count);
        foreach (var leaf in Leaves)
            _adjacency[leaf] = new List<Leaf>();

        for (int i = 0; i < Leaves.Count; i++)
        {
            for (int j = i + 1; j < Leaves.Count; j++)
            {
                if (TryGetSharedWall(Leaves[i].Rect, Leaves[j].Rect, minSharedWallToMerge, out _, out _))
                {
                    _adjacency[Leaves[i]].Add(Leaves[j]);
                    _adjacency[Leaves[j]].Add(Leaves[i]);
                }
            }
        }
    }

    private void BuildConnectedRooms(System.Random rng)
    {
        int target = Mathf.Max(1, roomCount);

        BuildAdjacency();

        for (int attempt = 0; attempt < Mathf.Max(1, maxGenerationAttempts); attempt++)
        {
            if (BuildRooms(target, MIN_FLOOR_SQUARE, MAX_FLOOR_SQUARE, rng))
                return;
        }

        Debug.LogWarning($"Не удалось построить {target} связных комнат за {maxGenerationAttempts} попыток.");
    }

    // Одна попытка: комнаты строятся одна за другой, каждая — рядом с уже построенными
    private bool BuildRooms(int targetCount, int minArea, int maxArea, System.Random rng)
    {
        Rooms.Clear();

        if (Leaves.Count == 0)
            return false;

        var source = zoneCatalog.GetRoomConfigs(currentZone);
        int maxRepeats = Mathf.Max(1, maxSameRoomTypeCount);

        // Пул: каждый конфиг максимум maxRepeats раз (копия, каталог не портим)
        var pool = new List<RoomConfig>(source.Count * maxRepeats);
        foreach (var config in source)
            for (int r = 0; r < maxRepeats; r++)
                pool.Add(config);

        if (pool.Count < targetCount)
            return false;

        pool.Shuffle(rng);

        var used = new HashSet<Leaf>();
        int totalArea = 0;

        for (int i = 0; i < pool.Count && Rooms.Count < targetCount; i++)
        {
            if (!TryBuildRoom(pool[i], used, rng, out var roomLeaves, out int roomArea))
                continue; // некуда поставить — пробуем следующий элемент пула

            foreach (var leaf in roomLeaves)
                used.Add(leaf);

            Rooms.Add(new Room(roomLeaves, pool[i]));
            totalArea += roomArea;
        }

        if (Rooms.Count < targetCount)
            return false;

        if (minArea > 0 && totalArea < minArea) return false;
        if (maxArea > 0 && totalArea > maxArea) return false;

        return true;
    }

    // Пытается собрать комнату под конфиг из свободных листьев
    private bool TryBuildRoom(RoomConfig config, HashSet<Leaf> used, System.Random rng,
        out List<Leaf> roomLeaves, out int roomArea)
    {
        roomLeaves = null;
        roomArea = 0;

        // Стартовые листья: для первой комнаты любые, для остальных — свободные соседи построенных
        var starts = new List<Leaf>();
        if (used.Count == 0)
        {
            starts.AddRange(Leaves);
        }
        else
        {
            var set = new HashSet<Leaf>();
            foreach (var u in used)
                foreach (var n in _adjacency[u])
                    if (!used.Contains(n))
                        set.Add(n);
            starts.AddRange(set);
        }

        starts.Shuffle(rng);

        foreach (var start in starts)
        {
            if (TryGrowRoom(start, config, used, rng, out roomLeaves, out roomArea))
                return true;
        }

        roomLeaves = null;
        return false;
    }

    // Растим комнату от стартового листа, пока не наберём площадь конфига
    private bool TryGrowRoom(Leaf start, RoomConfig config, HashSet<Leaf> used, System.Random rng,
        out List<Leaf> leaves, out int area)
    {
        leaves = new List<Leaf> { start };
        area = AreaOf(start);

        if (area > config.MaxRoomSquare)
            return false;

        var candidates = new List<Leaf>();
        int maxLeaves = Mathf.Max(1, maxLeavesPerRoom);

        while (leaves.Count < maxLeaves)
        {
            // Минимума ещё нет — растём обязательно, иначе по шансу слияния
            if (area >= config.MinRoomSquare && rng.NextDouble() >= mergeChance)
                break;

            candidates.Clear();
            foreach (var leaf in leaves)
            {
                foreach (var n in _adjacency[leaf])
                {
                    if (used.Contains(n) || leaves.Contains(n) || candidates.Contains(n))
                        continue;
                    if (area + AreaOf(n) > config.MaxRoomSquare)
                        continue;

                    candidates.Add(n);
                }
            }

            if (candidates.Count == 0)
                break;

            var pick = candidates[rng.Next(candidates.Count)];
            leaves.Add(pick);
            area += AreaOf(pick);
        }

        return area >= config.MinRoomSquare;
    }

    private bool TryGetSharedWall(RectInt a, RectInt b, int minShared,
        out Vector2Int start, out Vector2Int end)
    {
        start = end = Vector2Int.zero;

        // Рядом по X — стена вертикальная
        if (a.xMax == b.xMin || b.xMax == a.xMin)
        {
            int x = a.xMax == b.xMin ? a.xMax : b.xMax;
            int from = Mathf.Max(a.yMin, b.yMin);
            int to = Mathf.Min(a.yMax, b.yMax);
            start = new Vector2Int(x, from);
            end = new Vector2Int(x, to);
            return to - from >= minShared;
        }

        // Рядом по Y — стена горизонтальная
        if (a.yMax == b.yMin || b.yMax == a.yMin)
        {
            int y = a.yMax == b.yMin ? a.yMax : b.yMax;
            int from = Mathf.Max(a.xMin, b.xMin);
            int to = Mathf.Min(a.xMax, b.xMax);
            start = new Vector2Int(from, y);
            end = new Vector2Int(to, y);
            return to - from >= minShared;
        }

        return false;
    }

    // Комната с некоторым шансом забирает соседние свободные листья.
    // areaBudget — сколько площади ещё можно добавить. Возвращает добавленную площадь.
    // private int GrowRoom(Room room, System.Random rng, int areaBudget)
    // {
    //     int added = 0;
    //
    //     if (rng.NextDouble() >= mergeChance) 
    //         return 0;
    //
    //     int targetCount = rng.Next(2, Mathf.Max(2, maxLeavesPerRoom) + 1);
    //
    //     while (room.Leaves.Count < targetCount)
    //     {
    //         var candidates = new List<Leaf>();
    //         foreach (var leaf in Leaves)
    //         {
    //             if (leaf.Room == null
    //                 && AreaOf(leaf) <= areaBudget - added
    //                 && room.IsAdjacentTo(leaf, minSharedWallToMerge))
    //             {
    //                 candidates.Add(leaf);
    //             }
    //         }
    //
    //         if (candidates.Count == 0) 
    //             break;
    //
    //         var pick = candidates[rng.Next(candidates.Count)];
    //         room.Add(pick);
    //         added += AreaOf(pick);
    //     }
    //
    //     return added;
    // }

    //Если суммарная площадь меньше минимума — добавляем комнатам соседние свободные листья
    // private bool GrowToMinArea(int minArea, int maxArea, System.Random rng)
    // {
    //     int area = GetTotalArea();
    //
    //     while (area < minArea)
    //     {
    //         var options = new List<(Room, Leaf)>();
    //
    //         foreach (var room in Rooms)
    //         {
    //             foreach (var leaf in Leaves)
    //             {
    //                 if (area + AreaOf(leaf) > maxArea) 
    //                     continue;
    //
    //                 if (room.IsAdjacentTo(leaf, minSharedWallToMerge))
    //                     options.Add((room, leaf));
    //             }
    //         }
    //
    //         if (options.Count == 0) 
    //             return false;
    //
    //         var (chosenRoom, chosenLeaf) = options[rng.Next(options.Count)];
    //         
    //         chosenRoom.Add(chosenLeaf);
    //         area += AreaOf(chosenLeaf);
    //     }
    //     
    //     return area <= maxArea;
    // }
    // private void DeleteEmptyLeafs()
    // {
    //     Leaves.RemoveAll(a => a.Room == null);
    // }
    
    
    // private bool AddStartAndEndRooms(System.Random rng)
    // {
    //     StartRoom = null;
    //     EndRoom = null;
    //
    //     int w = Mathf.Max(1, SpecialRoomSizeX);
    //     int h = Mathf.Max(1, SpecialRoomSizeY);
    //
    //     var candidates = GetSpecialRoomCandidates(w, h);
    //
    //     if (!TryPickOppositeRects(candidates, rng, out var startRect, out var endRect))
    //         return false;
    //
    //     StartRoom = new Room();
    //     EndRoom = new Room();
    //     
    //     StartRoom.Add(new Leaf(startRect));
    //     EndRoom.Add(new Leaf(endRect));
    //     return true;
    // }
    
//     private List<RectInt> GetSpecialRoomCandidates(int x, int y)
// {
//     var result = new HashSet<RectInt>();
//
//     x = Mathf.Max(1, x);
//
//     foreach (var room in Rooms)
//     {
//         foreach (var leaf in room.Leaves)
//         {
//             RectInt r = leaf.Rect;
//             
//             // СЛЕВА
//             TryAddCandidate(
//                 result,
//                 new RectInt(
//                     r.xMin - x,
//                     r.yMin,
//                     x,
//                     y
//                 )
//             );
//
//             // СПРАВА
//             TryAddCandidate(
//                 result,
//                 new RectInt(
//                     r.xMax,
//                     r.yMin,
//                     x,
//                     y
//                 )
//             );
//         }
//     }
//
//     return new List<RectInt>(result);
// }
    
    private bool TryPickOppositeRects(List<RectInt> candidates, System.Random rng,
        out RectInt startRect, out RectInt endRect)
    {
        startRect = endRect = default;

        if (candidates.Count == 0) return false;

        // Разброс центров кандидатов по осям
        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;
        foreach (var r in candidates)
        {
            float cx = r.x + r.width / 2f;
            float cy = r.y + r.height / 2f;
            minX = Mathf.Min(minX, cx);
            maxX = Mathf.Max(maxX, cx);
            minY = Mathf.Min(minY, cy);
            maxY = Mathf.Max(maxY, cy);
        }

        // Разносим начало и конец вдоль оси, где у уровня больше места
        float rangeX = maxX - minX;
        float rangeY = maxY - minY;
        bool horizontal = Mathf.Approximately(rangeX, rangeY) ? rng.Next(2) == 0 : rangeX > rangeY;

        float lo = horizontal ? minX : minY;
        float hi = horizontal ? maxX : maxY;
        float zone = (hi - lo) * Mathf.Clamp(specialRoomsEdgeZone, 0.01f, 0.5f);

        float Projection(RectInt r) => horizontal ? r.x + r.width / 2f : r.y + r.height / 2f;

        // Кандидаты у «нижнего» и у «верхнего» края уровня
        var lowPool = candidates.FindAll(r => Projection(r) <= lo + zone);
        var highPool = candidates.FindAll(r => Projection(r) >= hi - zone);
        if (lowPool.Count == 0 || highPool.Count == 0) return false;

        // Случайно решаем, какой край будет началом
        bool startIsLow = rng.Next(2) == 0;
        var startPool = startIsLow ? lowPool : highPool;
        var endPool = startIsLow ? highPool : lowPool;

        startRect = startPool[rng.Next(startPool.Count)];

        // В лямбде нельзя использовать out-параметр, поэтому берём локальную копию
        var chosenStart = startRect;
        endPool.RemoveAll(r => RectsOverlap(r, chosenStart));
        if (endPool.Count == 0) return false;

        endRect = endPool[rng.Next(endPool.Count)];
        return true;
    }
    
    private void TryAddCandidate(HashSet<RectInt> set, RectInt rect)
    {
        // Не должна накладываться на существующие комнаты
        foreach (var room in Rooms)
        {
            foreach (var leaf in room.Leaves)
            {
                if (RectsOverlap(rect, leaf))
                    return;
            }
        }

        set.Add(rect);
    }
    
    
    //UI======================================================================
    
    
#if UNITY_EDITOR
    // Подпись ставим в центр самого большого прямоугольника комнаты
    private Vector3 GetRoomLabelPos(Room room)
    {
        RectInt best = room.Leaves[0];
        foreach (var r in room.Leaves)
        {
            if (r.width * r.height > best.width * best.height)
                best = r;
        }

        return transform.position + new Vector3(
            best.x + best.width / 2f,
            best.y + best.height / 2f,
            0);
    }
#endif

    // Визуализация в Scene/Game view (плоскость XY)
    private void OnDrawGizmos()
    {
        if (Rooms == null) return;

        // Заливка: у каждой комнаты свой цвет
        for (int i = 0; i < Rooms.Count; i++)
        {
            Color c = Color.HSVToRGB(i / (float)Mathf.Max(1, Rooms.Count), 0.6f, 0.9f);
            c.a = 0.3f;
            Gizmos.color = c;

            foreach (var leaf in Rooms[i].Leaves)
            {
                var r = leaf;
                Vector3 center = transform.position + new Vector3(r.x + r.width / 2f, r.y + r.height / 2f, 0);
                Gizmos.DrawCube(center, new Vector3(r.width, r.height, 0.01f));
            }
        }
        
        void FillRoom(Room room, Color color)
        {
            Gizmos.color = color;

            foreach (var leaf in room.Leaves)
            {
                var r = leaf;
                Vector3 center = transform.position + new Vector3(r.x + r.width / 2f, r.y + r.height / 2f, 0);
                Gizmos.DrawCube(center, new Vector3(r.width, r.height, 0.01f));
            }
        }
        
        if (StartRoom != null) FillRoom(StartRoom, new Color(0f, 1f, 0f, 0.7f));
        if (EndRoom != null) FillRoom(EndRoom, new Color(1f, 0f, 0f, 0.7f));
        

        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(
            transform.position + new Vector3(mapWidth / 2f, mapHeight / 2f, 0),
            new Vector3(mapWidth, mapHeight, 0));
        
        Gizmos.color = Color.cyan;
        foreach (var room in Rooms)
        {
            foreach (var (s, e) in room.Walls)
            {
                Gizmos.DrawLine(
                    transform.position + new Vector3(s.x, s.y, 0),
                    transform.position + new Vector3(e.x, e.y, 0));
            }
        }
        
        Gizmos.color = Color.cyan;

        void DrawWalls(Room room)
        {
            if (room == null) return;
            foreach (var (s, e) in room.Walls)
            {
                Gizmos.DrawLine(
                    transform.position + new Vector3(s.x, s.y, 0),
                    transform.position + new Vector3(e.x, e.y, 0));
            }
        }

        foreach (var room in Rooms)
            DrawWalls(room);
        DrawWalls(StartRoom);
        DrawWalls(EndRoom);
        
#if UNITY_EDITOR
        var style = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 14
        };
        style.normal.textColor = Color.white;

        foreach (var room in Rooms)
        {
            if (room.Leaves.Count == 0) continue;
            Handles.Label(GetRoomLabelPos(room), $"{room.Type}\n{room.GetRoomSquare()}", style);
        }

        if (StartRoom != null && StartRoom.Leaves.Count > 0)
            Handles.Label(GetRoomLabelPos(StartRoom), "START", style);
        if (EndRoom != null && EndRoom.Leaves.Count > 0)
            Handles.Label(GetRoomLabelPos(EndRoom), "END", style);
#endif
    }
}