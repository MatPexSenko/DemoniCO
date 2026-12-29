using System;
using UnityEngine;

namespace Game.GameEntities
{
    public sealed class CollectableComponent
    {
        private object _collector;
        public Transform Transform { get; }
        public bool IsCollected { get; private set; }
        public bool IsAvailable => !IsCollected && _collector == null;
        public event Action<Transform> SelectionChanged;
        public event Action Collected;

        internal event Action Respawned;

        internal void Respawn()
        {
            IsCollected = false;
            _collector = null;
            Respawned?.Invoke();
        }

        public CollectableComponent(Transform transform) => Transform = transform;

        public bool IsReservedBy(object collector) => _collector != null && _collector == collector;

        public bool TryReserve(object collector, Transform origin)
        {
            if (!IsAvailable || collector == null) return false;
            _collector = collector;
            SelectionChanged?.Invoke(origin);
            return true;
        }

        public void Release(object collector)
        {
            if (!IsReservedBy(collector)) return;
            _collector = null;
            SelectionChanged?.Invoke(null);
        }

        public bool TryCollect(object collector)
        {
            if (!IsReservedBy(collector) || IsCollected) return false;
            IsCollected = true;
            _collector = null;
            Collected?.Invoke();
            return true;
        }
    }
}
