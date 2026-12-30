using System.Collections.Generic;
using Game.WeaponEntities;
using UnityEngine;
using Zenject;
using WeaponConfig = Game.WeaponEntities.WeaponInstaller;

namespace Game.GameEntities
{
    public class CharacterInstaller : MonoInstaller
    {
        [SerializeField]
        private Transform _transform;
        
        [SerializeField]
        private Transform _dragTransform;

        [SerializeField]
        private int _maxHealth = 100;

        [SerializeField]
        private TeamType _teamType;

        [SerializeField]
        private CharacterMotor.Settings _moveSettings;
        
        [SerializeField]
        private CharacterController _characterController;
        
        [SerializeField]
        private Transform _firePoint;

        [SerializeField] private List<WeaponConfig> _weapons;
        
        [SerializeField]
        private WeaponInventoryComponent.Settings _toolSlotsSettings;
        
        [SerializeField]
        private StatsComponent.Settings _statsSettings;
        
        [SerializeField]
        private GameEntity _owner;
        
        public override void InstallBindings()
        {
            //Вырезать!
            Container.Bind<WeaponFactory>()
                .AsSingle();
            Container.Bind<TrashBagFactory>().AsSingle().WithArguments(transform);
            Container.Bind<DirtFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<MopCleaningJobs>().AsSingle();
            
            this.Container.BindInterfacesAndSelfTo<CharacterComponent>().AsSingle().NonLazy();
            this.Container.BindInterfacesAndSelfTo<TransformComponent>().AsSingle().WithArguments(_transform);
            this.Container.BindInterfacesAndSelfTo<HealthComponent>().AsSingle().WithArguments(_maxHealth);
            this.Container.BindInterfacesAndSelfTo<TeamComponent>().AsSingle().WithArguments(_teamType);
            this.Container.BindInterfacesAndSelfTo<CharacterMotor>().AsSingle().WithArguments(_characterController,_moveSettings);
            this.Container.BindInterfacesAndSelfTo<FireComponent>().AsSingle().WithArguments(_firePoint);
            this.Container.BindInterfacesAndSelfTo<DragComponent>().AsSingle().WithArguments(_dragTransform);
            this.Container.BindInterfacesAndSelfTo<StatsComponent>().AsSingle().WithArguments(_statsSettings);
            
            Container.Bind<WeaponInventoryComponent.Settings>()
                .FromMethod(_ => CreateWeapon(_weapons.ToArray()))
                .AsSingle();

            Container.BindInterfacesAndSelfTo<WeaponInventoryComponent>()
                .AsSingle();
            
            //this.Container.BindInterfacesAndSelfTo<ToolSwapComponent>().AsSingle().WithArguments(Camera.main.transform);
            
        }

        public WeaponInventoryComponent.Settings CreateWeapon(WeaponConfig[] installer)
        {
            var factory = new WeaponFactory();

            foreach (var config in installer)
            {
                var weapon = factory.Create(config, _owner, _firePoint);

                if (_toolSlotsSettings.HasMopSlot && weapon.Get<WeaponTypeComponent>().Type == WeaponType.Mop)
                    _toolSlotsSettings.Mop = weapon;
                
                if (_toolSlotsSettings.HasTrashBagSlot && weapon.Get<WeaponTypeComponent>().Type == WeaponType.TrashBag)
                    _toolSlotsSettings.TrashBag = weapon;

                if (_toolSlotsSettings.HasSpecialSlot && weapon.Get<WeaponTypeComponent>().Type == WeaponType.Special)
                    _toolSlotsSettings.Special = weapon;

                if (_toolSlotsSettings.HasWaterGunSlot && weapon.Get<WeaponTypeComponent>().Type == WeaponType.WaterGun)
                    _toolSlotsSettings.WaterGun = weapon;
                
                if (_toolSlotsSettings.HasHandsSlot && weapon.Get<WeaponTypeComponent>().Type == WeaponType.Hands)
                    _toolSlotsSettings.Hands = weapon;

            }
            return _toolSlotsSettings;
        }
    }
}
