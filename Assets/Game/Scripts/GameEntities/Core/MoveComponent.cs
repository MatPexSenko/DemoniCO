using System;
using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class MoveComponent : IFixedTickable
    {
        [Serializable]
        public sealed class Settings
        {
            [field: SerializeField]
            public float Speed { get; private set; }
        }
        
        public interface ICondition
        {
            bool Evaluate();
        }
        
        public event Action<Vector3> OnMoved;

        public bool IsMoving => _moveDirection.HasValue;

        private readonly Settings _settings;
        private readonly TransformComponent _transform;
        private ICondition _condition;
        private Vector3? _moveDirection;
        
        public MoveComponent(TransformComponent transform, Settings settings)
        {
            _transform = transform;
            _settings = settings;
        }

        public void SetCondition(ICondition condition)
        {
            _condition = condition;
        }

        public void Move(Vector3 direction)
        {
            if (direction != Vector3.zero)
                _moveDirection = direction;
        }
        
        void IFixedTickable.FixedTick()
        {
            if (!_moveDirection.HasValue)
                return;

            Vector3 direction = _moveDirection.Value;
            _moveDirection = null;

            if (_condition != null && !_condition.Evaluate())
                return;
            
            _transform.Position += direction * (Time.fixedDeltaTime * _settings.Speed);
            _transform.Rotation = Quaternion.LookRotation(direction, Vector3.up);
            this.OnMoved?.Invoke(direction);
        }
    }
}