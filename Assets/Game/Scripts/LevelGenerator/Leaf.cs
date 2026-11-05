using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

/// <summary>
/// Узел BSP-дерева. Если у узла нет детей — это лист.
/// </summary>
public class Leaf
{
    public readonly List<Leaf> Neighbors = new(6);
    public bool Used;   // заменяет HashSet<Leaf>
    
    public RectInt Rect;
    [CanBeNull] public readonly Leaf Parent;
    
    public Leaf LeftLeaf;
    public Leaf RightLeaf;

    /// <summary>Комната, в которую вошёл этот лист (заполняется после объединения).</summary>
    //public Room Room;

    public bool IsLeaf => LeftLeaf == null && RightLeaf == null;
    
    public Leaf(RectInt rect)
    {
        Rect = rect;
        //Room = null;
    }

    /// <summary>
    /// Пытается разделить лист на два. Возвращает true, если разделение удалось.
    /// </summary>
    public bool Split(int minLeafSize, System.Random rng)
    {
        if (!IsLeaf) return false;
        
        bool splitHorizontally;
        if (Rect.width > Rect.height * 1.25f) splitHorizontally = false;
        else if (Rect.height > Rect.width * 1.25f) splitHorizontally = true;
        else splitHorizontally = rng.Next(0, 2) == 0;
        
        int max = (splitHorizontally ? Rect.height : Rect.width) - minLeafSize;
        
        if (max < minLeafSize) return false;

        int split = rng.Next(minLeafSize, max + 1);

        if (splitHorizontally)
        {
            LeftLeaf = new Leaf(new RectInt(Rect.x, Rect.y, Rect.width, split));
            RightLeaf = new Leaf(new RectInt(Rect.x, Rect.y + split, Rect.width, Rect.height - split));
        }
        else
        {
            LeftLeaf = new Leaf(new RectInt(Rect.x, Rect.y, split, Rect.height));
            RightLeaf = new Leaf(new RectInt(Rect.x + split, Rect.y, Rect.width - split, Rect.height));
        }
        return true;
    }

    /// <summary>
    /// Проверяет, что два листа касаются стороной, и возвращает общий отрезок стены.
    /// minShared — минимальная длина общей стены (в клетках).
    /// </summary>
    
}