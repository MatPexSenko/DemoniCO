using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Game
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMotor : IFixedTickable
    {
        private readonly CharacterController _controller;
        private Vector3? _moveRequest;
        private Quaternion _rotationRequest = Quaternion.identity;
        private float _verticalVelocity;
        private bool _jumpRequested;
        private readonly Settings _settings;
        
        private ICondition _condition;

        public float Speed
        {
            get => _settings.Speed;
            set => _settings.Speed = Mathf.Max(0f, value);
        }
        
        [Serializable]
        public sealed class Settings
        {
            [field: SerializeField]
            public float Speed { get; internal set; }
        }
        public interface ICondition
        {
            bool Evaluate();
        }

        public CharacterMotor(CharacterController controller, CharacterMotor.Settings settings)
        {
            _controller = controller;
            _settings = settings;
        }
        
        public void SetCondition(ICondition condition)
        {
            _condition = condition;
        }
        public void Move(Vector3 moveRequest)
        {
            _moveRequest = moveRequest;
        }

        public void Rotate(Quaternion rotateRequest)
        {
            _rotationRequest = rotateRequest;
        }

        public void SetJumpRequest()
        {
            _jumpRequested = true;
        }

        public void FixedTick()
        {
            if (!_moveRequest.HasValue)
                return;
            
            if (!_condition.Evaluate())
                return;
            
            bool isGrounded = _controller.isGrounded;

            if (isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;
            
            if (_jumpRequested && isGrounded)
            {
                _verticalVelocity = Mathf.Sqrt(2 * -2f * -9.8f);
            }
            
            _jumpRequested = false;
            _verticalVelocity += -9.8f * Time.fixedDeltaTime;

            Vector3 horizontalMove = Vector3.ClampMagnitude(
                new Vector3(_moveRequest.Value.x, 0f, _moveRequest.Value.z),
                1f
            );

            Vector3 velocity = horizontalMove * _settings.Speed;
            velocity.y = _verticalVelocity;

            _controller.Move(velocity * Time.fixedDeltaTime);
            _moveRequest = Vector3.zero;

            if (_rotationRequest != Quaternion.identity)
            {
                _controller.transform.rotation = _rotationRequest;
                _rotationRequest = Quaternion.identity;
            }
        }
    }
}