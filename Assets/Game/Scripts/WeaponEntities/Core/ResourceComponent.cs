using System;

namespace Game.WeaponEntities
{
    public sealed class ResourceComponent
    {
        public int Current { get; private set; }

        public int Max { get; }

        public int Spent => Max - Current;

        public bool IsEmpty => Current <= 0;

        public bool IsFull => Current >= Max;

        public event Action<int> OnChanged;

        public ResourceComponent(int max)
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

        public void Refill()
        {
            Add(Spent);
        }

        public void Add(int amount)
        {
            if (amount <= 0 || IsFull)
                return;

            Current += Math.Min(amount, Spent);

            OnChanged?.Invoke(Current);
        }
    }
}
