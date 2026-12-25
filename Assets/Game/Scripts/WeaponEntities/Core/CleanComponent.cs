using System;
using Game.WeaponEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class CleanComponent : WeaponComponent.IAction
    {
        private readonly Transform _origin;

        private readonly BrushComponent _brush;
        private readonly CleanlinessComponent _cleanliness;
        private readonly HealthComponent _health;

        private readonly float _distance;
        private readonly int _layerMask;

        public CleanComponent(
            Transform origin,
            BrushComponent brush,
            CleanlinessComponent cleanliness,
            HealthComponent health,
            float distance,
            int layerMask)
        {
            _origin = origin;
            _brush = brush;
            _cleanliness = cleanliness;
            _health = health;
            _distance = distance;
            _layerMask = layerMask;
        }

        public bool CanExecute()
        {
            return _origin != null &&
                   _health.IsAlive &&
                   _brush.IsValid;
        }

        public void Execute()
        {
            var hits = Physics.RaycastAll(
                _origin.position,
                _origin.forward,
                _distance,
                _layerMask,
                QueryTriggerInteraction.Ignore);

            if (hits.Length == 0)
                return;

            Array.Sort(hits, CompareDistance);

            if (hits[0].collider.TryGetComponent<Bucket>(
                    out var bucket))
            {
                Wash(bucket);
                return;
            }

            foreach (var hit in hits)
            {
                if (_cleanliness.IsDirty)
                    break;

                if (hit.collider is not MeshCollider mesh)
                    continue;

                if (!mesh.TryGetComponent<DirtModel>(out var dirt))
                    continue;

                if (!dirt.isActiveAndEnabled)
                    continue;

                Clean(dirt, hit.textureCoord);
            }
        }

        private void Clean(DirtModel dirt, Vector2 uv)
        {
            var samples = _brush.BuildSamples(
                uv,
                dirt.MaskSize);

            int budget = _cleanliness.Current;

            dirt.CleanSamples(samples, ref budget);

            int spent = _cleanliness.Current - budget;

            _cleanliness.Spend(spent);
        }

        private void Wash(Bucket bucket)
        {
            if (bucket.UseCount <= 0)
                return;

            if (_cleanliness.IsClean)
                return;

            bucket.UseCount--;

            _cleanliness.Wash();
        }

        private static int CompareDistance(
            RaycastHit a,
            RaycastHit b)
        {
            return a.distance.CompareTo(b.distance);
        }
    }
}