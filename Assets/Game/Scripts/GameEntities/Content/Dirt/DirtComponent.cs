using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

namespace Game.GameEntities
{
    public sealed class DirtComponent
    {
        private readonly DirtMaskComponent _mask;
        private readonly int _cleanPercent;
        private Action _finishPending;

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
            _finishPending?.Invoke();
            if (_mask.IsDisposed || IsCleaned || budget <= 0 || samples == null) return 0;

            int spent = _mask.Clean(samples, budget);
            if (spent > 0) NotifyProgress();
            return spent;
        }

        internal bool TryCopyMask(NativeList<Color32> buffer)
        {
            // Serialize overlapping strokes, even when they come from different owners.
            _finishPending?.Invoke();
            if (_mask.IsDisposed || IsCleaned) return false;
            _mask.CopyTo(buffer);
            return true;
        }

        internal void SetPending(Action complete) => _finishPending = complete;

        internal bool ApplyResult(NativeArray<Color32> pixels, CleanJobResult result)
        {
            _finishPending = null;
            if (_mask.IsDisposed || result.Spent == 0) return false;
            _mask.Apply(pixels, result.RemovedAlpha);
            NotifyProgress();
            return true;
        }

        private void NotifyProgress()
        {
            OnProgressChanged?.Invoke(Progress);
            if (IsCleaned) OnCleaned?.Invoke();
        }
    }
}
