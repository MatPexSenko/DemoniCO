using System.Collections.Generic;
using Game.GameEntities;

namespace Game.WeaponEntities
{
    public sealed class CollectComponent : WeaponComponent.IHoldAction
    {
        private readonly ResourceComponent _space;
        private readonly TrashDetectorComponent _detector;
        private readonly List<CollectableComponent> _selected = new(TrashBagInstaller.Capacity);
        private float _elapsed;

        public int SelectedCount => _selected.Count;
        public event System.Action Collected;

        public CollectComponent(ResourceComponent space, TrashDetectorComponent detector)
        {
            _space = space;
            _detector = detector;
        }

        public bool CanExecute() => !_space.IsEmpty && _detector.Origin != null;

        public void Execute()
        {
            _elapsed = 0;
            SelectTarget();
        }

        public void Tick(float deltaTime)
        {
            _elapsed += deltaTime;
            if (_elapsed >= 0.1f)
            {
                _elapsed = 0;
                RemoveInvalid();
            }
            SelectTarget();
        }

        private void SelectTarget()
        {
            if (_selected.Count >= _space.Current || !_detector.TryGetTarget(out var item)) return;
            if (item.TryReserve(this, _detector.Origin)) _selected.Add(item);
        }

        private void RemoveInvalid()
        {
            for (int i = _selected.Count - 1; i >= 0; --i)
            {
                var item = _selected[i];
                if (item.IsReservedBy(this) && _detector.InReach(item)) continue;
                item.Release(this);
                _selected.RemoveAt(i);
            }
        }

        public void Release()
        {
            RemoveInvalid();
            bool collected = false;
            foreach (var item in _selected)
            {
                if (!_space.IsEmpty && item.TryCollect(this))
                    collected |= _space.TrySpend();
                else
                    item.Release(this);
            }
            _selected.Clear();
            if (collected) Collected?.Invoke();
        }

        public void Cancel()
        {
            foreach (var item in _selected)
                item.Release(this);
            _selected.Clear();
        }
    }
}
