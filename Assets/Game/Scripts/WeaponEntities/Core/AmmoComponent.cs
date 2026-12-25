using System;

namespace Game.WeaponEntities
{
    public sealed class AmmoComponent
    {
        public int Current { get; private set; }

        public int Max { get; }

        public bool IsEmpty => Current <= 0;

        public bool IsFull => Current >= Max;

        public event Action<int> OnChanged;

        public AmmoComponent(int max)
        {
            Max = Math.Max(1, max);
            Current = Max;
        }

        public bool TrySpend(int amount = 1)
        {
            if (amount <= 0 || Current < amount)
                return false;

            Current -= amount;

            OnChanged?.Invoke(Current);

            return true;
        }

        public void Reload()
        {
            Current = Max;

            OnChanged?.Invoke(Current);
        }

        public void AddAmmo(int amount)
        {
            if (amount <= 0)
                return;

            Current += Math.Min(amount, Max - Current);

            OnChanged?.Invoke(Current);
        }
    }
}