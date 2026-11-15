using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public sealed class DragBehaviour : IGameEntityInit, IGameEntityFixedTick
    {
        private const float FollowSpeed = 5f;
        private const float RotationSpeed = 8f;
        private const float InheritMultiplier = 1f;
        private const float MaxSpeed = 25f;

        // true: берём только поворот камеры по Y, чтобы предмет не наклонялся вместе с взглядом вверх/вниз
        private const bool YawOnly = true;

        private IVariable<IGameEntity> _holder;
        private IVariable<Vector3> _position;
        private IVariable<Vector3> _throwVelocity;
        private Rigidbody _rigidbody;

        private Transform _camera;

        private bool _wasDragging;
        private Vector3 _dragVelocity;

        public void Init(IGameEntity entity)
        {
            _position = entity.GetPosition();
            _throwVelocity = entity.GetThrowVelocity();
            _rigidbody = entity.GetRigidBody();
            _holder = entity.GetInteractor();
        }

        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            if (_holder.Value != null)
            {
                Vector3 targetPosition = _holder.Value.GetDragPosition().Value;

                Vector3 current = _position.Value;
                Vector3 next = Vector3.Lerp(current, targetPosition, deltaTime * FollowSpeed);
                _position.Value = next;

                if (entity.TryGetDragRotation(out var dragRotation))
                {
                    Quaternion target = GetCameraRotation() * dragRotation.Value;

                    Quaternion nextRotation = Quaternion.Slerp(
                        _rigidbody.rotation,
                        target,
                        deltaTime * RotationSpeed
                    );
                    _rigidbody.MoveRotation(nextRotation);
                }

                Vector3 instant = (next - current) / deltaTime;
                _dragVelocity = Vector3.Lerp(_dragVelocity, instant, 0.5f);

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

        private Quaternion GetCameraRotation()
        {
            if (_camera == null)
            {
                Camera cam = Camera.main;
                if (cam == null)
                    return Quaternion.identity;

                _camera = cam.transform;
            }

            return YawOnly
                ? Quaternion.Euler(0f, _camera.eulerAngles.y, 0f)
                : _camera.rotation;
        }

        private void Release()
        {
            Vector3 velocity = _throwVelocity.Value != Vector3.zero
                ? _throwVelocity.Value
                : _dragVelocity * InheritMultiplier;

            velocity = Vector3.ClampMagnitude(velocity, MaxSpeed);

            _rigidbody.useGravity = true;
            _rigidbody.linearVelocity = velocity;

            _throwVelocity.Value = Vector3.zero;
            _dragVelocity = Vector3.zero;
        }
    }
}