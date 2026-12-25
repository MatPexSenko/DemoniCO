using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public class DragComponent : IFixedTickable
    {
        private GameEntity _heldEntity;
        private Transform _originalParent;
        
        private readonly Transform _dragTransform;
        
        public DragComponent(Transform dragTransform)
        {
            _dragTransform = dragTransform;
        }
        public void Drag()
        {
            if (_heldEntity != null)
            {
                Drop();
                return;
            }

            Transform origin = Camera.main.transform;

            if (!Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, 5f))
                return;

            if (hit.collider.TryGetComponent<GameEntity>(out var gameEntity) &&
                hit.collider.tag == "Draggable")
                PickUp(gameEntity);
        }

        private void PickUp(GameEntity entity)
        {
            _heldEntity = entity;

            _heldEntity.TryGet<RigidBodyComponent>(out var rigidBody);
            rigidBody.DragBody.useGravity = false;
        }

        public void FixedTick()
        {
            if (_heldEntity == null)
                return;

            var x = _heldEntity.Get<TransformComponent>();
            
            x.Position = Vector3.Lerp(x.Position, _dragTransform.position, 0.3f);
            x.Rotation = Quaternion.Lerp(x.Rotation, _dragTransform.rotation, 0.3f);
        }

        private void Drop()
        {
            if (_heldEntity == null)
                return;

            _heldEntity.TryGet<RigidBodyComponent>(out var rigidBody);

            rigidBody.DragBody.useGravity = true;
            _heldEntity = null;
        }

        private void OnDisable() => Drop();
    }
}