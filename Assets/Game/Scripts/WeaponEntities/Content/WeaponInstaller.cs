using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public abstract class WeaponInstaller : ScriptableObject
    {
        public abstract WeaponType Slot { get; }

        public virtual void Install(
            WeaponEntity entity,
            IGameEntity owner,
            Transform firePoint)
        {
            entity.Add(new OwnerComponent(owner));
        }
    }
}
