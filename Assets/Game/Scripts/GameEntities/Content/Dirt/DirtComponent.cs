using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.GameEntities
{
    public sealed class DirtComponent
    {
        private readonly DirtMaskComponent _mask;
        private readonly int _cleanPercent;

        public event Action<float> OnProgressChanged;
        public event Action OnCleaned;

        public Vector2Int MaskSize => _mask.MaskSize;
        public float Progress => _mask.InitialDirt == 0 ? 1f :
            1f - (float)_mask.CurrentDirt / _mask.InitialDirt;
        public bool IsCleaned => _mask.CurrentDirt * 100 <= _mask.InitialDirt * (100 - _cleanPercent);

        public DirtComponent(DirtMaskComponent mask, int cleanPercent)
        {
            _mask = mask;
            _cleanPercent = cleanPercent;
        }

        public int Clean(IReadOnlyList<CleanSample> samples, int budget)
        {
            if (IsCleaned || budget <= 0 || samples == null) return 0;

            int spent = _mask.Clean(samples, budget);
            if (spent == 0) return 0;

            OnProgressChanged?.Invoke(Progress);
            if (IsCleaned) OnCleaned?.Invoke();
            return spent;
        }
    }
}
