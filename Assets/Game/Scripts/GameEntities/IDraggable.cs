using UnityEngine;

namespace Game
{
    public interface IDraggable
    {
        Rigidbody DragBody { get; }
    }
}