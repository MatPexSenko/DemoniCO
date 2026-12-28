using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class TrashDetectorComponent
    {
        private readonly Transform _origin;
        private readonly float _range;
        private readonly int _trashMask;
        private readonly int _obstacles;

        public Transform Origin => _origin;

        public TrashDetectorComponent(Transform origin, float range, int trashMask, int obstacles)
        {
            _origin = origin;
            _range = range;
            _trashMask = trashMask;
            _obstacles = obstacles;
        }

        public bool InReach(CollectableComponent item)
        {
            if (!_origin || !item.Transform || !item.Transform.gameObject.activeInHierarchy) return false;
            var target = item.Transform.position;
            return (target - _origin.position).sqrMagnitude <= _range * _range &&
                   !Physics.Linecast(_origin.position, target, _obstacles, QueryTriggerInteraction.Ignore);
        }

        public bool TryGetTarget(out CollectableComponent item)
        {
            item = null;
            if (!_origin || !Physics.Raycast(_origin.position, _origin.forward, out var hit, _range,
                    _trashMask | _obstacles, QueryTriggerInteraction.Ignore))
                return false;

            if ((_trashMask & (1 << hit.collider.gameObject.layer)) == 0) return false;
            var entity = hit.collider.GetComponentInParent<GameEntity>();
            return entity && entity.Initialized && entity.CompareTag("Trash") &&
                   entity.TryGet(out item) && item.IsAvailable && InReach(item);
        }
    }
}
