using System;

namespace Game.WeaponEntities
{
    public sealed class DamageComponent
    {
        public int Damage { get; private set; }

        public event Action<int> OnChanged;

        public DamageComponent(int damage)
        {
            Damage = Math.Max(0, damage);
        }

        public void SetDamage(int damage)
        {
            Damage = Math.Max(0, damage);

            OnChanged?.Invoke(Damage);
        }

        public void AddDamage(int amount)
        {
            SetDamage(Damage + amount);
        }
    }
}