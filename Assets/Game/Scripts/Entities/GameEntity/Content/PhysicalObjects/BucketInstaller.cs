using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class BucketInstaller : GameEntityInstaller
    {
        [SerializeField]
        private int _health;
        
        [SerializeField]
        private int _maxHealth;
        
        [SerializeField]
        private TransformInstaller transformInstaller;
        
        [SerializeField]
        private RigidBodyInstaller rigidBodyInstaller;
        
        [SerializeField]
        private DraggableInstaller draggableInstaller;
        
        public override void Install(IGameEntity entity)
        {
            entity.AddBucketTag();
            
            transformInstaller.Install(entity);
            rigidBodyInstaller.Install(entity);
            draggableInstaller.Install(entity);
            
            entity.AddHealth(new ReactiveVariable<int>(_maxHealth));
            entity.AddBehaviour(new BackFlipBehavior());
        }
    }
}