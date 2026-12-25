using System;
using Game.GameEntities;

namespace Game.WeaponEntities
{
    public sealed class OwnerComponent
    {
        public IGameEntity Owner { get; private set; }

        public event Action<IGameEntity> OnOwnerChanged;

        public OwnerComponent(IGameEntity owner)
        {
            Owner = owner;
        }

        public void SetOwner(IGameEntity owner)
        {
            if (Owner == owner)
                return;

            Owner = owner;

            OnOwnerChanged?.Invoke(owner);
        }
    }
}