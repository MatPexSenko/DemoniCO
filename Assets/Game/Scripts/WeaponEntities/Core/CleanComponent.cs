using System;
using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class CleanComponent : WeaponComponent.ITimedAction
    {
        private readonly Transform _origin;

        private readonly BrushComponent _brush;
        private readonly MopCleaningJobs _jobs;
        private RaycastHit[] _hits = new RaycastHit[16];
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
            MopCleaningJobs jobs,
            ResourceComponent cleanliness,
            HealthComponent health,
            SpreadDirtComponent spreadDirt,
            float distance,
            int layerMask,
            float cleanDelay)
        {
            _origin = origin;
            _brush = brush;
            _jobs = jobs;
            _jobs.PrepareBrush(brush);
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

        internal bool CanRepeat()
        {
            // A long frame can end the swing and trigger a repeat before LateTick.
            _jobs.Complete();
            return !_cleanliness.IsEmpty;
        }

        private void ApplyCleaning()
        {
            if (!CanExecute()) return;

            _jobs.Complete();
            int count = FindHits();
            if (count == 0) return;

            if (_cleanliness.IsEmpty)
            {
                SpreadOrWash(count);
                return;
            }

            var entity = _hits[0].collider.GetComponentInParent<GameEntity>();
            if (TryWash(entity)) return;

            for (int i = 0; i < count; i++)
            {
                if (_cleanliness.IsEmpty)
                    break;

                var hit = _hits[i];
                if (hit.collider is not MeshCollider mesh)
                    continue;

                var target = mesh.GetComponentInParent<GameEntity>();
                if (!target || !target.Initialized || !target.TryGet<DirtComponent>(out var dirt) || dirt.IsCleaned)
                    continue;

                _jobs.Schedule(_brush, dirt, hit.textureCoord, _cleanliness);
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

        private void SpreadOrWash(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var hit = _hits[i];
                var target = hit.collider.GetComponentInParent<GameEntity>();
                if (target && target.Initialized && target.TryGet<DirtComponent>(out _))
                    continue;

                if (!TryWash(target)) _spreadDirt.Spread(hit);
                return;
            }
        }

        private int FindHits()
        {
            var ray = new Ray(_origin.position, _origin.forward);
            int count;
            while ((count = Physics.RaycastNonAlloc(ray, _hits, _distance, _layerMask,
                       QueryTriggerInteraction.Ignore)) == _hits.Length)
            {
                // A full buffer can omit the nearest hit. Grow and query again.
                Array.Resize(ref _hits, _hits.Length * 2);
            }

            // Small, usually single-hit ranges. Ignore stale slots from previous casts.
            for (int i = 1; i < count; i++)
            {
                var hit = _hits[i];
                int j = i;
                while (j > 0 && _hits[j - 1].distance > hit.distance)
                {
                    _hits[j] = _hits[j - 1];
                    j--;
                }
                _hits[j] = hit;
            }
            return count;
        }
    }
}
