using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class DraggableItemInstaller : GameEntityInstaller
    {
        // [SerializeField]
        // private InteractibleInstaller interactibleInstaller;
        
        [SerializeField]
        private TransformInstaller transformInstaller;
        
        [SerializeField]
        private RigidBodyInstaller rigidBodyInstaller;
        
        [SerializeField]
        private DraggableInstaller draggableInstaller;

        public override void Install(IGameEntity entity)
        {
            //interactibleInstaller.Install(entity);
            transformInstaller.Install(entity);
            rigidBodyInstaller.Install(entity);
            draggableInstaller.Install(entity);

            // entity.GetInteractCommand()
            //     .AddAction((_) => entity.GetDragPosition().Value = _.GetDragPosition().Value)
            //     .AddAction((_) => _.GetDragItem().Value = entity)
            //     .AddAction((_) => entity.GetRigidBody().useGravity = false);
        }
    }
}