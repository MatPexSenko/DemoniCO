using Game.WeaponEntities;
using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class SpillComponent : IFixedTickable
    {
        private readonly TransformComponent _transform;
        private readonly ResourceComponent _water;
        private readonly float _spillCos;

        public SpillComponent(TransformComponent transform, ResourceComponent water, float spillAngle)
        {
            _transform = transform;
            _water = water;
            _spillCos = Mathf.Cos(spillAngle * Mathf.Deg2Rad);
        }

        public void FixedTick() => CheckTilt();

        public void CheckTilt()
        {
            if (_water.IsEmpty) return;

            var up = _transform.Rotation * Vector3.up;
            if (up.y > _spillCos + 0.000001f) return;

            _water.TrySpend(_water.Current);
        }
    }
}
