using UnityEngine;

namespace Game.GameEntities
{
    public sealed class TransformComponent
    {
        private readonly Transform _transform;

        public Vector3 Position
        {
            get => _transform.position;
            set => _transform.position = value;
        }

        public Quaternion Rotation
        {
            get => _transform.rotation;
            set => _transform.rotation = value;
        }

        public Vector3 Forward => _transform.forward;

        public TransformComponent(Transform transform)
        {
            _transform = transform;
        }
    }
}