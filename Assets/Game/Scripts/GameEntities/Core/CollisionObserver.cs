using System;
using UnityEngine;

namespace Game.GameEntities
{
    [DisallowMultipleComponent]
    public sealed class CollisionObserver : MonoBehaviour
    {
        public event Action<Collision> OnContact;

        private void OnCollisionEnter(Collision collision) => OnContact?.Invoke(collision);
        private void OnCollisionStay(Collision collision) => OnContact?.Invoke(collision);
    }
}
