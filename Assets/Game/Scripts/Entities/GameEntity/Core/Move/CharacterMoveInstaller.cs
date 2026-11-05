using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public sealed class CharacterMoveInstaller : IGameEntityInstaller
    {
        [SerializeField]
        private MoveInstaller _moveInstaller;
        
        [SerializeField]
        private ReactiveVariable<float> _moveSpeed;
        
        public void Install(IGameEntity entity)
        {
            _moveInstaller.Install(entity);
            
            entity.AddMoveSpeed(_moveSpeed);
            
            entity.GetMoveCondition().Add(_ => entity.IsHealthExist());
            entity.GetMoveAction().Add(entity.MoveStep);
            
        }
    }
}