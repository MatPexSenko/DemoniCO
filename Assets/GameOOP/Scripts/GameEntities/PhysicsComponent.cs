using UnityEngine;

namespace Game
{
    [RequireComponent(typeof(Rigidbody))]
    public class PhysicsComponent :  MonoBehaviour
    {
        [SerializeField]
        private Rigidbody _rigidbody;
    }
}