using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Комната — один или несколько соседних листьев, объединённых вместе.
/// </summary>
public class Room
{
    public List<RectInt> Leaves = new List<RectInt>();
    
    public readonly RoomConfig RoomConfig;
    
    public RoomType Type => RoomConfig.Type;

    /// <summary>Внешние стены комнаты (заполняется в BuildWalls).</summary>
    public List<(Vector2Int start, Vector2Int end)> Walls { get; private set; } =
        new List<(Vector2Int, Vector2Int)>();

    public Room(RectInt square,RoomConfig roomConfig)
    {
        RoomConfig = roomConfig;
        Leaves.Add(square);
    }
    
    public Room(IEnumerable<RectInt> square,RoomConfig roomConfig)
    {
        RoomConfig = roomConfig;
        foreach (RectInt leaf in square)
            Leaves.Add(leaf);
    }
    public Room(IEnumerable<Leaf> square,RoomConfig roomConfig)
    {
        RoomConfig = roomConfig;
        foreach (Leaf leaf in square)
            Leaves.Add(leaf.Rect);
    }

    public int GetRoomSquare()
    {
        var square = 0;
    
        foreach (var leaf in Leaves)
        {
            square += leaf.width * leaf.height;
        }
    
        return square;
    }

   
    public void CutWalls(Vector2Int start, Vector2Int end)
    {
        bool horizontal = start.y == end.y;
        int fixedCoord = horizontal ? start.y : start.x;
        int cutFrom = horizontal ? Mathf.Min(start.x, end.x) : Mathf.Min(start.y, end.y);
        int cutTo   = horizontal ? Mathf.Max(start.x, end.x) : Mathf.Max(start.y, end.y);

        var result = new List<(Vector2Int start, Vector2Int end)>();

        foreach (var wall in Walls)
        {
            bool wallHorizontal = wall.start.y == wall.end.y;
            int wallFixed = wallHorizontal ? wall.start.y : wall.start.x;

            // Другая ориентация или другая линия — оставляем как есть
            if (wallHorizontal != horizontal || wallFixed != fixedCoord)
            {
                result.Add(wall);
                continue;
            }

            int from = wallHorizontal ? wall.start.x : wall.start.y;
            int to   = wallHorizontal ? wall.end.x   : wall.end.y;

            int lo = Mathf.Max(from, cutFrom);
            int hi = Mathf.Min(to, cutTo);

            if (lo >= hi) // перекрытия нет
            {
                result.Add(wall);
                continue;
            }

            if (from < lo) result.Add(MakeWall(horizontal, fixedCoord, from, lo));
            if (hi < to)   result.Add(MakeWall(horizontal, fixedCoord, hi, to));
        }

        Walls.Clear();
        Walls.AddRange(result);
    }

    private static (Vector2Int, Vector2Int) MakeWall(bool horizontal, int fixedCoord, int from, int to)
    {
        return horizontal
            ? (new Vector2Int(from, fixedCoord), new Vector2Int(to, fixedCoord))
            : (new Vector2Int(fixedCoord, from), new Vector2Int(fixedCoord, to));
    }

    /// <summary>
/// Строит стены по внешней границе комнаты.
/// Границы между листьями внутри одной комнаты стен не получают.
/// </summary>
public List<(Vector2Int start, Vector2Int end)> BuildWalls()
{
    Walls.Clear();

    foreach (var r in Leaves)
    {
        AddSide(r, true,  r.yMin, r.xMin, r.xMax, true);   // нижняя сторона
        AddSide(r, true,  r.yMax, r.xMin, r.xMax, false);  // верхняя сторона
        AddSide(r, false, r.xMin, r.yMin, r.yMax, true);   // левая сторона
        AddSide(r, false, r.xMax, r.yMin, r.yMax, false);  // правая сторона
    }

    return Walls;
}

// horizontal = true: сторона лежит на линии y = fixedCoord и идёт по x от from до to
// horizontal = false: сторона лежит на линии x = fixedCoord и идёт по y от from до to
// isMinSide: сторона является нижней/левой (сосед должен примыкать своей максимальной гранью)
private void AddSide(RectInt self, bool horizontal, int fixedCoord, int from, int to, bool isMinSide)
{
    // Свободные (не закрытые соседними листьями этой же комнаты) участки: x = начало, y = конец
    var free = new List<Vector2Int> { new Vector2Int(from, to) };

    foreach (var o in Leaves)
    {
        if (o.Equals(self)) continue;

        bool touches;
        int oFrom, oTo;

        if (horizontal)
        {
            touches = isMinSide ? o.yMax == fixedCoord : o.yMin == fixedCoord;
            oFrom = o.xMin;
            oTo = o.xMax;
        }
        else
        {
            touches = isMinSide ? o.xMax == fixedCoord : o.xMin == fixedCoord;
            oFrom = o.yMin;
            oTo = o.yMax;
        }

        if (!touches) continue;

        // Вычитаем перекрытие с соседним листом
        var next = new List<Vector2Int>();
        foreach (var seg in free)
        {
            int lo = Mathf.Max(seg.x, oFrom);
            int hi = Mathf.Min(seg.y, oTo);

            if (lo >= hi)
            {
                next.Add(seg);
                continue;
            }

            if (seg.x < lo) next.Add(new Vector2Int(seg.x, lo));
            if (hi < seg.y) next.Add(new Vector2Int(hi, seg.y));
        }

        free = next;
        if (free.Count == 0) return;
    }

    foreach (var seg in free)
    {
        if (horizontal)
            Walls.Add((new Vector2Int(seg.x, fixedCoord), new Vector2Int(seg.y, fixedCoord)));
        else
            Walls.Add((new Vector2Int(fixedCoord, seg.x), new Vector2Int(fixedCoord, seg.y)));
    }
}
}