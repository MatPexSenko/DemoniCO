using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class BoxInstaller : GameEntityInstaller
    {
        [SerializeField]
        private InteractibleInstaller interactibleInstaller;
        
        [SerializeField]
        private TransformInstaller transformInstaller;
        
        [SerializeField]
        private RigidBodyInstaller rigidBodyInstaller;
        
        [SerializeField]
        private GrabableInstaller grabableInstaller;

        public override void Install(IGameEntity entity)
        {
            entity.AddDraggableTag();
            
            interactibleInstaller.Install(entity);
            transformInstaller.Install(entity);
            rigidBodyInstaller.Install(entity);
            grabableInstaller.Install(entity);
            
            entity.AddBehaviour<DragBehaviour>();
            
            entity.AddThrowVelocity(new ReactiveVariable<Vector3>());
            entity.AddBehaviour(new DragBehaviour());
            
            entity.GetInteractAction().Add((_) =>  entity.GetDragPosition().Value = _.GetDragPosition().Value);
            entity.GetInteractAction().Add((_) =>  _.GetDragItem().Value = entity);
            entity.GetInteractAction().Add((_) =>  entity.GetRigidBody().useGravity = false );
        }
    }
}