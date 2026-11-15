using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public sealed class BackFlipBehavior : IGameEntityInit, IGameEntityFixedTick
    {
        private const float FlipAngle = 65f;       // с этого угла ведро считается опрокинутым

        private IVariable<Quaternion> _currentRotation;
        private IVariable<int> _currentHealth;

        public void Init(IGameEntity entity)
        {
            _currentRotation = entity.GetRotation();
            _currentHealth = entity.GetHealth();
        }

        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            Vector3 bucketUp = _currentRotation.Value * Vector3.up;
            float angle = Vector3.Angle(bucketUp, Vector3.up);
            if (angle >= FlipAngle)
                _currentHealth.Value = 0;
        }
    }
}