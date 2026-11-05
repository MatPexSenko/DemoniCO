using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public sealed class DragBehaviour : IGameEntityInit, IGameEntityFixedTick
    {
        private const float FollowSpeed = 5f;
        private const float InheritMultiplier = 1f;   // сколько скорости руки передаётся предмету
        private const float MaxSpeed = 25f;           // потолок скорости вылета

        private IVariable<Transform> _dragPosition;
        private IVariable<Vector3> _position;
        private IVariable<Vector3> _throwVelocity;
        private Rigidbody _rigidbody;

        private bool _wasDragging;
        private Vector3 _dragVelocity;
        private Quaternion _dragRotation;

        public void Init(IGameEntity entity)
        {
            _dragPosition = entity.GetDragPosition();
            _position = entity.GetPosition();
            _throwVelocity = entity.GetThrowVelocity();
            _rigidbody = entity.GetRigidBody();
        }

        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            Transform target = _dragPosition.Value;

            if (target != null)
            {
                Vector3 current = _position.Value;
                Vector3 next = Vector3.Lerp(current, target.position, deltaTime * FollowSpeed);
                _position.Value = next;

                // Скорость, с которой предмет едет за рукой (сглажена, чтобы не было рывков)
                Vector3 instant = (next - current) / deltaTime;
                _dragVelocity = Vector3.Lerp(_dragVelocity, instant, 0.5f);

                // Пока тащим, физика не должна накапливать скорость
                _rigidbody.linearVelocity = Vector3.zero;
                _rigidbody.angularVelocity = Vector3.zero;

                _wasDragging = true;
                return;
            }

            if (_wasDragging)
            {
                Release();
                _wasDragging = false;
            }
        }

        private void Release()
        {
            Vector3 velocity = _throwVelocity.Value != Vector3.zero
                ? _throwVelocity.Value                    // осознанный бросок
                : _dragVelocity * InheritMultiplier;      // просто отпустили

            velocity = Vector3.ClampMagnitude(velocity, MaxSpeed);

            _rigidbody.useGravity = true;
            _rigidbody.linearVelocity = velocity;

            _throwVelocity.Value = Vector3.zero;
            _dragVelocity = Vector3.zero;
        }
    }
}