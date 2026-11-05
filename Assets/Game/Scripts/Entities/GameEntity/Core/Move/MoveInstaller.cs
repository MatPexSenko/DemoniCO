using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public sealed class MoveInstaller : IGameEntityInstaller
    {
        public void Install(IGameEntity entity)
        {
            entity.AddMoveableTag();
            entity.AddMoveRequest(new Request<Vector3>());
            entity.AddMoveCondition(new AndExpression<Vector3>());
            entity.AddMoveAction(new CompositeAction<Vector3, float>());
            entity.AddMoveEvent(new Event<Vector3>());
            
            entity.AddBehaviour<MoveBehavior>();
            
        }
    }
}