using Atomic.Entities;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Game
{
    public sealed class RotateBehavior : IGameEntityFixedTick
    {
        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            Quaternion rotateDirection = entity.GetRotateDirection();
            
            entity.GetRotation().Value = rotateDirection;
        }
    }
}