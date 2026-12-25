using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public class EnemyInstaller : MonoInstaller
    {
        [SerializeField]
        private Transform _transform;
        
        // [SerializeField]
        // private Transform _dragTransform;

        [SerializeField]
        private int _maxHealth = 100;

        [SerializeField]
        private TeamType _teamType;

        [SerializeField]
        private CharacterMotor.Settings _moveSettings;
        
        [SerializeField]
        private CharacterController _characterController;
        
        // [SerializeField]
        // private Transform _firePoint;
        
        // [SerializeField]
        // private EntityInventoryComponent.Settings _toolSlotsSettings;
        //
        // [SerializeField]
        // private StatsComponent.Settings _statsSettings;
        
        public override void InstallBindings()
        {
            this.Container.BindInterfacesAndSelfTo<EnemyComponent>().AsSingle().NonLazy();
            this.Container.BindInterfacesAndSelfTo<TransformComponent>().AsSingle().WithArguments(_transform);
            this.Container.BindInterfacesAndSelfTo<HealthComponent>().AsSingle().WithArguments(_maxHealth);
            this.Container.BindInterfacesAndSelfTo<TeamComponent>().AsSingle().WithArguments(_teamType);
            this.Container.BindInterfacesAndSelfTo<CharacterMotor>().AsSingle().WithArguments(_characterController,_moveSettings);
            // this.Container.BindInterfacesAndSelfTo<FireComponent>().AsSingle().WithArguments(_firePoint);
            // this.Container.BindInterfacesAndSelfTo<EntityInventoryComponent>().AsSingle().WithArguments(_toolSlotsSettings);
            // this.Container.BindInterfacesAndSelfTo<StatsComponent>().AsSingle().WithArguments(_statsSettings);
            //this.Container.BindInterfacesAndSelfTo<ToolSwapComponent>().AsSingle().WithArguments(Camera.main.transform);
            // this.Container.BindInterfacesAndSelfTo<DragComponent>().AsSingle().WithArguments(_dragTransform);
        }
    }
}