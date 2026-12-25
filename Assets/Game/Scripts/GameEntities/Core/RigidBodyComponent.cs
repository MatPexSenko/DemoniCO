using UnityEngine;

namespace Game.GameEntities
{
    public class RigidBodyComponent
    {
        [SerializeField]
        private readonly Rigidbody _rigidbody;

        public Rigidbody DragBody => _rigidbody;

        public RigidBodyComponent(Rigidbody rigidbody)
        {
            _rigidbody = rigidbody;
        }
    }
}