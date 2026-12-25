using Game.GameEntities;
using UnityEngine;

namespace Game
{
    public abstract class WeaponTool : MonoBehaviour
    {
        protected IGameEntity Owner { get; private set; }

        public abstract WeaponType Slot { get; }
        public abstract void Use();
        
        internal void BindOwner(IGameEntity owner)
        {
            if (owner == null || Owner == owner)
                return;

            bool firstOwner = Owner == null;
            Owner = owner;
            OnOwnerChanged(firstOwner);
        }

        protected virtual void OnOwnerChanged(bool firstOwner) { }

        public virtual void OnPickedUp()
        {
            
        }

        public virtual void Drop()
        {
            
        }
    }
}