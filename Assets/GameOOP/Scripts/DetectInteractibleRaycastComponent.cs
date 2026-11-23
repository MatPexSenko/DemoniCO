using UnityEngine;

namespace Game
{
    public sealed class DetectInteractibleRaycastComponent : MonoBehaviour
    {
        [SerializeField] private Transform _origin;
        [SerializeField, Min(0f)] private float _distance = 3f;
        [SerializeField] private LayerMask _layerMask = ~0;

        [SerializeField]
        private IInteractible _target;

        private void FixedUpdate()
        {
            Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit, _distance, _layerMask);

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
            Transform origin = _origin != null
                ? _origin
                : Camera.main != null
                    ? Camera.main.transform
                    : transform;

            Gizmos.color = _target != null ? Color.green : Color.red;
            Gizmos.DrawRay(origin.position, origin.forward * _distance);
        }
    }
}