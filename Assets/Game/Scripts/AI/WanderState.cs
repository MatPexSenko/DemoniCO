using Game.GameEntities;
using Modules.AI;
using Modules.FSM;
using UnityEngine;
using Zenject;

namespace Game.AI
{
    [DisallowMultipleComponent, RequireComponent(typeof(Blackboard), typeof(WanderTargetSelector))]
    public sealed class WanderState : State
    {
        [SerializeField, Min(0.05f)] private float _arrivalDistance = 0.2f;
        [SerializeField, Min(1f)] private float _turnSpeed = 360f;
        [SerializeField, Min(0f)] private float _minPause = 0.25f;
        [SerializeField, Min(0f)] private float _maxPause = 1.2f;

        private Blackboard _board;
        private WanderTargetSelector _selector;
        private CharacterMotor _motor;
        private TransformComponent _body;
        private HealthComponent _health;
        private float _pauseLeft;
        private float _stuckTime;
        private float _bestDistance;

        [Inject]
        private void Construct(CharacterMotor motor, TransformComponent body, HealthComponent health)
        {
            _motor = motor;
            _body = body;
            _health = health;
        }

        public override void OnEnter()
        {
            _board = GetComponent<Blackboard>();
            _selector = GetComponent<WanderTargetSelector>();
            _board.AddTag(EnemyBlackboard.IsWaiting);
            _pauseLeft = 0f;
        }

        public override void OnUpdate(float deltaTime)
        {
            if (!_health.IsAlive) return;

            if (_board.HasTag(EnemyBlackboard.IsWaiting))
            {
                _pauseLeft -= deltaTime;
                if (_pauseLeft > 0f) return;
                if (!_selector.TryChooseTarget())
                {
                    _pauseLeft = 0.3f;
                    return;
                }

                _board.DelTag(EnemyBlackboard.IsWaiting);
                _bestDistance = float.PositiveInfinity;
                _stuckTime = 0f;
            }

            var offset = _board.GetValue(EnemyBlackboard.MoveTarget) - _body.Position;
            offset.y = 0f;
            float distance = offset.magnitude;
            var direction = offset.normalized;
            if (distance < _bestDistance - 0.02f)
            {
                _bestDistance = distance;
                _stuckTime = 0f;
            }
            else _stuckTime += deltaTime;

            if (distance <= _arrivalDistance || _stuckTime >= 0.6f || !_selector.HasGroundAhead(direction))
            {
                _motor.Move(Vector3.zero);
                _board.AddTag(EnemyBlackboard.IsWaiting);
                _pauseLeft = Random.Range(_minPause, Mathf.Max(_minPause, _maxPause));
                return;
            }

            var rotation = Quaternion.RotateTowards(_body.Rotation,
                Quaternion.LookRotation(direction), _turnSpeed * deltaTime);
            _motor.Rotate(rotation);
            _motor.Move(direction);
        }

        public override void OnExit()
        {
            _motor?.Move(Vector3.zero);
            _board.DelTag(EnemyBlackboard.IsWaiting);
        }
    }
}
