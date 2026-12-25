using System;

namespace Game.WeaponEntities
{
    public sealed class CleanlinessComponent
    {
        public int Current { get; private set; }

        public int Max { get; }

        public bool IsDirty => Current <= 0;

        public bool IsClean => Current == Max;

        public event Action<int> OnChanged;

        public CleanlinessComponent(int max)
        {
            Max = Math.Max(1, max);
            Current = Max;
        }

        public void Spend(int amount)
        {
            if (amount <= 0)
                return;

            Current = Math.Max(0, Current - amount);

            OnChanged?.Invoke(Current);
        }

        public void Wash()
        {
            Current = Max;

            OnChanged?.Invoke(Current);
        }
    }
}