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
        public event Action OnVictory;

        public void Initialize()
        {
            InitialTrash = TrashRemaining;
            InitialDirt = DirtRemaining;
        }

        internal void RegisterTrash() => TrashRemaining++;
        internal void RegisterDirt() => DirtRemaining++;

        internal void CollectTrash()
        {
            TrashRemaining--;
            CheckVictory();
        }

        internal void CleanDirt()
        {
            DirtRemaining--;
            CheckVictory();
        }

        private void CheckVictory()
        {
            if (HasWon || InitialCount == 0 || CleanedCount * 100 < InitialCount * VictoryPercent)
                return;

            HasWon = true;
            Debug.Log($"Победа! Чистота этажа {Progress:P1}.");
            OnVictory?.Invoke();
        }
    }
}
