using UnityEngine;
using System;
using Game.WeaponEntities;
using Zenject;

namespace Game.GameEntities
{
    public sealed class DragComponent : IFixedTickable, IDisposable, WeaponComponent.IAction
    {
        private Rigidbody _heldBody;
        private TransformComponent _heldTransform;
        private Quaternion _rotationOffset;
        private bool _originalGravity;

        public bool IsHolding => _heldBody != null;
        public event Action OnPickedUp;
        public event Action OnDropped;
        
        private readonly Transform _dragTransform;
        
        public DragComponent(Transform dragTransform)
        {
            _dragTransform = dragTransform;
        }

        public bool CanExecute() => IsHolding || _dragTransform != null;

        public void Execute()
        {
            if (IsHolding)
            {
                Drop();
                return;
            }

            var camera = Camera.main;
            if (camera == null || _dragTransform == null)
                return;

            Transform origin = camera.transform;

            if (!Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, 5f))
                return;

            if (hit.collider.TryGetComponent<GameEntity>(out var gameEntity) &&
                (hit.collider.CompareTag("Draggable") || gameEntity.TryGetComponent<DraggableInstaller>(out _)))
                PickUp(gameEntity);
        }

        private void PickUp(GameEntity entity)
        {
            if (!entity.TryGet<RigidBodyComponent>(out var rigidBody) || rigidBody.DragBody == null ||
                !entity.TryGet<TransformComponent>(out var heldTransform))
                return;

            _heldBody = rigidBody.DragBody;
            _heldTransform = heldTransform;
            _originalGravity = _heldBody.useGravity;
            _heldBody.useGravity = false;
            _rotationOffset = Quaternion.Inverse(_dragTransform.rotation) * heldTransform.Rotation;
            OnPickedUp?.Invoke();
        }

        public void RotateHeld(Vector2 degrees, Quaternion cameraRotation)
        {
            if (!IsHolding || degrees == Vector2.zero)
                return;

            // Express the camera axes in the hold point's local space.
            var axes = Quaternion.Inverse(_dragTransform.rotation) * cameraRotation;
            var delta = Quaternion.AngleAxis(degrees.x, axes * Vector3.up)
                      * Quaternion.AngleAxis(-degrees.y, axes * Vector3.right);
            _rotationOffset = (delta * _rotationOffset).normalized;
        }

        public void FixedTick()
        {
            if (!IsHolding)
                return;

            _heldTransform.Position = Vector3.Lerp(_heldTransform.Position, _dragTransform.position, 0.3f);
            _heldTransform.Rotation = Quaternion.Slerp(
                _heldTransform.Rotation, _dragTransform.rotation * _rotationOffset, 0.3f);
        }

        public void Drop()
        {
            if (_heldTransform == null)
                return;

            if (IsHolding)
                _heldBody.useGravity = _originalGravity;
            _heldBody = null;
            _heldTransform = null;
            OnDropped?.Invoke();
        }

        public void Dispose() => Drop();
    }
}
