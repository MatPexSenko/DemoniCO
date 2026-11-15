using Atomic.Elements;
using JetBrains.Annotations;
using UnityEngine;
using Event = Atomic.Elements.Event;

namespace Game
{
    public class WeaponInstaller : WeaponEntityInstaller
    {
        [SerializeField]
        private Optional<Cooldown> _cooldown;
        
        [SerializeField]
        private GameEntity _startOwner;

        [SerializeField]
        private GameEntity _weaponPrefab;
        
        [SerializeField] 
        [CanBeNull] 
        private GameEntity _trashPrefab;

        public override void Install(IWeaponEntity entity)
        {
            entity.AddOwner(new Variable<IGameEntity>(_startOwner));
            
            entity.AddFireCommand(new Command());
            
            entity.AddTrashPrefab(_trashPrefab);
            
            entity.AddChangeWeaponCommand(new Command());
            
            //entity.AddWeaponPrefab(_weaponPrefab);
            //
            // var parameterKeys = new List<string>();
            // entity.AddDynamicParameterNames(parameterKeys);
            //
            // if (_cooldown)
            // {
            //     Cooldown cooldown = _cooldown.Value;
            //     entity.AddFireCooldown(cooldown);
            //     entity.GetFireCondition().Add(() => entity.GetFireCooldown().IsCompleted());
            //     entity.GetFireAction().Add(() => entity.GetFireCooldown().ResetTime());
            //     entity.WhenFixedTick(cooldown.Tick);
            // }
            //
            // if (_ammo)
            // {
            //     entity.AddAmmo(_ammo.Value);
            //     entity.GetFireCondition().Add(() => entity.GetAmmo().Value > 0);
            //     entity.GetFireAction().Add(() => entity.GetAmmo().Value--);
            //     parameterKeys.Add(nameof(GameEntityAPI.Ammo));
            // }
            //
            // if (_health)
            // {
            //     entity.AddHealth(_health.Value);
            //     entity.GetFireCondition().Add(() => entity.GetHealth().Value > 0);
            //     entity.GetFireAction().Add(() => entity.GetHealth().Value -= 3);
            //     parameterKeys.Add(nameof(GameEntityAPI.Health));
            // }
            //
        }
    }
}