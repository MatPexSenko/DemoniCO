using System;
using UnityEngine;

namespace Game
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ControllerHitEvents : MonoBehaviour
    {
        public event Action<ControllerColliderHit> OnHit;

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            OnHit?.Invoke(hit);
        }
    }
}