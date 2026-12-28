using System;

namespace Game.WeaponEntities
{
    public sealed class Timer
    {
        private readonly Action _onElapsed;

        public float Duration { get; }
        public float Remaining { get; private set; }
        public bool IsRunning => Remaining > 0f;

        public Timer(float duration, Action onElapsed)
        {
            Duration = Math.Max(0f, duration);
            _onElapsed = onElapsed ?? throw new ArgumentNullException(nameof(onElapsed));
        }

        public void Start()
        {
            Remaining = Duration;
            if (!IsRunning) _onElapsed();
        }

        public void Tick(float deltaTime)
        {
            if (!IsRunning || deltaTime <= 0f) return;
            Remaining -= deltaTime;
            if (Remaining > 0.000001f) return;

            Remaining = 0f;
            _onElapsed();
        }

        public void Cancel() => Remaining = 0f;
    }
}
