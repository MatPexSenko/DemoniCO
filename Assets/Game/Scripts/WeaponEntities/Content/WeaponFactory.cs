using System;
using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class WeaponFactory
    {
        public WeaponEntity Create(
            WeaponInstaller installer,
            IGameEntity owner,
            Transform firePoint)
        {
            if (installer == null)
                throw new ArgumentNullException(nameof(installer));

            if (owner == null)
                throw new ArgumentNullException(nameof(owner));
            if (firePoint == null)
                throw new ArgumentNullException(nameof(firePoint));

            var entity = new WeaponEntity(installer.Slot);

            installer.Install(entity, owner, firePoint);

            return entity;
        }
    }
}
