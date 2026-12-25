using UnityEngine;

namespace Game
{
    public sealed class DetectInteractibleRaycastComponent : MonoBehaviour
    {
        private Character _character;
        private IInteractible _target;

        private void Awake()
        {
            _character = GetComponentInParent<Character>();
        }

        private void FixedUpdate()
        {
            if (_character == null)
                return;

            Transform origin = _character.CameraTransform;
            if (origin == null)
                return;

            Physics.Raycast(origin.position, origin.forward, out RaycastHit hit,
                _character.InteractionDistance, _character.InteractionLayerMask);

            if (hit.collider == null)
            {
                _target = null;
                return;
            }
            if (hit.collider.TryGetComponent(out IInteractible interactible))
            {
                _target = interactible;
                return;
            }
            
        }

        public void Interact()
        {
            if (_target != null)
                _target.Interact();
        }

        private void OnDrawGizmos()
        {
            var character = _character != null ? _character : GetComponentInParent<Character>();
            if (character == null)
                return;

            Transform origin = character.CameraTransform;
            if (origin == null)
                origin = transform;

            Gizmos.color = _target != null ? Color.green : Color.red;
            Gizmos.DrawRay(origin.position, origin.forward * character.InteractionDistance);
        }
    }
}