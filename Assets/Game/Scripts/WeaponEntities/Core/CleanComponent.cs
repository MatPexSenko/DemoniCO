using System;
using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class CleanComponent : WeaponComponent.ITimedAction
    {
        private readonly Transform _origin;

        private readonly BrushComponent _brush;
        private readonly ResourceComponent _cleanliness;
        private readonly HealthComponent _health;
        private readonly SpreadDirtComponent _spreadDirt;

        private readonly float _distance;
        private readonly int _layerMask;

        public Timer Delay { get; }
        public event Action Washed;

        public CleanComponent(
            Transform origin,
            BrushComponent brush,
            ResourceComponent cleanliness,
            HealthComponent health,
            SpreadDirtComponent spreadDirt,
            float distance,
            int layerMask,
            float cleanDelay)
        {
            _origin = origin;
            _brush = brush;
            _cleanliness = cleanliness;
            _health = health;
            _spreadDirt = spreadDirt;
            _distance = distance;
            _layerMask = layerMask;
            Delay = new Timer(cleanDelay, ApplyCleaning);
        }

        public bool CanExecute()
        {
            return !Delay.IsRunning && _origin != null &&
                   _health.IsAlive &&
                   _brush.IsValid;
        }

        public void Execute() => Delay.Start();

        private void ApplyCleaning()
        {
            if (!CanExecute()) return;

            var hits = Physics.RaycastAll(
                _origin.position,
                _origin.forward,
                _distance,
                _layerMask,
                QueryTriggerInteraction.Ignore);

            if (hits.Length == 0)
                return;

            Array.Sort(hits, CompareDistance);

            if (_cleanliness.IsEmpty)
            {
                SpreadOrWash(hits);
                return;
            }

            var entity = hits[0].collider.GetComponentInParent<GameEntity>();
            if (TryWash(entity)) return;

            foreach (var hit in hits)
            {
                if (_cleanliness.IsEmpty)
                    break;

                if (hit.collider is not MeshCollider mesh)
                    continue;

                var target = mesh.GetComponentInParent<GameEntity>();
                if (!target || !target.Initialized || !target.TryGet<DirtComponent>(out var dirt) || dirt.IsCleaned)
                    continue;

                Clean(dirt, hit.textureCoord);
            }
        }

        private bool TryWash(GameEntity entity)
        {
            if (!entity || !entity.Initialized || !entity.TryGet<WashComponent>(out var wash))
                return false;

            if (!_cleanliness.IsFull && wash.TryWash())
            {
                _cleanliness.Refill();
                Washed?.Invoke();
            }
            return true;
        }

        private void SpreadOrWash(RaycastHit[] hits)
        {
            foreach (var hit in hits)
            {
                var target = hit.collider.GetComponentInParent<GameEntity>();
                if (target && target.Initialized && target.TryGet<DirtComponent>(out _))
                    continue;

                if (!TryWash(target)) _spreadDirt.Spread(hit);
                return;
            }
        }

        private void Clean(DirtComponent dirt, Vector2 uv)
        {
            var samples = _brush.BuildSamples(
                uv,
                dirt.MaskSize);

            int spent = dirt.Clean(samples, _cleanliness.Current);
            _cleanliness.TrySpend(spent);
        }

        private static int CompareDistance(
            RaycastHit a,
            RaycastHit b)
        {
            return a.distance.CompareTo(b.distance);
        }
    }
}
