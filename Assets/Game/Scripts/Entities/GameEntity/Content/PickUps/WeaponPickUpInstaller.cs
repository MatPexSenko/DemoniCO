using Atomic.Elements;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game
{
    public sealed class WeaponPickUpInstaller : PickUpInstaller
    {
        [SerializeField]
        private WeaponEntity _weaponPrefab;

        [SerializeField]
        private Optional<Variable<int>> _ammo;

        [SerializeField]
        private Optional<ReactiveVariable<int>> _health;

        public override void Install(IGameEntity entity)
        {
            base.Install(entity);
            
            entity.AddWeaponPrefab( _weaponPrefab);

            entity.GetInteractCommand()
                .AddCondition(target => target.HasCharacterTag())
                .AddAction((target) => target.PickUpWeapon(entity));
        }
    }
}