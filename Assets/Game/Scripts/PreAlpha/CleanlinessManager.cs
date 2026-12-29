using System;
using UnityEngine;
using Zenject;

namespace Game.PreAlpha
{
    public sealed class CleanlinessManager : IInitializable
    {
        public const int VictoryPercent = 90;

        public int InitialTrash { get; private set; }
        public int InitialDirt { get; private set; }
        public int InitialCount => InitialTrash + InitialDirt;
        public int TrashRemaining { get; private set; }
        public int DirtRemaining { get; private set; }
        public int RemainingCount => TrashRemaining + DirtRemaining;

        // New spills and shards must be cleared before they can yield any net progress.
        public int CleanedCount => Mathf.Max(0, InitialCount - RemainingCount);
        public float Progress => InitialCount == 0 ? 0f : (float)CleanedCount / InitialCount;
        public bool HasWon { get; private set; }
        private bool _initialized;
        public event Action OnVictory;
        public event Action ProgressChanged;

        public void Initialize()
        {
            InitialTrash = TrashRemaining;
            InitialDirt = DirtRemaining;
            _initialized = true;
            ProgressChanged?.Invoke();
        }

        internal void RegisterTrash()
        {
            TrashRemaining++;
            if (_initialized) ProgressChanged?.Invoke();
        }

        internal void RegisterDirt()
        {
            DirtRemaining++;
            if (_initialized) ProgressChanged?.Invoke();
        }

        internal void CollectTrash()
        {
            TrashRemaining--;
            OnTargetRemoved();
        }

        internal void CleanDirt()
        {
            DirtRemaining--;
            OnTargetRemoved();
        }

        private void OnTargetRemoved()
        {
            if (!_initialized) return;
            ProgressChanged?.Invoke();
            if (HasWon || InitialCount == 0 || CleanedCount * 100 < InitialCount * VictoryPercent)
                return;

            HasWon = true;
            Debug.Log($"Победа! Чистота этажа {Progress:P1}.");
            OnVictory?.Invoke();
        }
    }
}
