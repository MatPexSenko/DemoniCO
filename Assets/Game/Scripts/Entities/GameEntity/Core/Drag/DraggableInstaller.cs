using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public sealed class DraggableInstaller : IGameEntityInstaller
    {
        [SerializeField] 
        private float _maxSpeed = 25f;
        [SerializeField] 
        private float _followSpeed = 5f;
        [SerializeField] 
        private float InheritMultiplier = 1f;

        [SerializeField] 
        private Optional<Vector3> _StatingDragRotation;
        public void Install(IGameEntity entity)
        {
            entity.AddDraggableTag();
            
            entity.AddInteractor(new Variable<IGameEntity>());
            
            entity.AddDragCommand(new Command<IGameEntity>());
            
            entity.AddMaxSpeed(new Const<float>(_maxSpeed));
            entity.AddInheritMultiplier(new Const<float>(InheritMultiplier));
            entity.AddFollowSpeed(new Const<float>(_followSpeed));
            entity.AddDragPosition(new Variable<Vector3>());

            if (_StatingDragRotation)
            {
                entity.AddDragRotation(new Variable<Quaternion>(Quaternion.Euler(_StatingDragRotation.Value)));
            }
            entity.AddThrowVelocity(new ReactiveVariable<Vector3>());
            
            entity.AddBehaviour(new DragBehaviour());
            
            entity.GetDragCommand()
                .AddAction((grabber) => entity.GetDragPosition().Value = grabber.GetDragPosition().Value)
                .AddAction((grabber) => grabber.GetDragItem().Value = entity)
                .AddAction((grabber) => entity.GetRigidBody().useGravity = false)
                .AddAction(grabber => entity.GetInteractor().Value = grabber);
        }
    }
}