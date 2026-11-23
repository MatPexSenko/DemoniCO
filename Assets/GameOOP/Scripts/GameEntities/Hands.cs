using UnityEngine;

namespace Game
{
    public class Hands : MonoBehaviour
    {
        [SerializeField] private Transform _rayOrigin;
        [SerializeField, Min(0f)] private float _pickupDistance = 3f;
        [SerializeField, Min(0f)] private float _holdDistance = 1.25f;
        [SerializeField] private LayerMask _pickupLayerMask = ~0;

        private Rigidbody _heldBody;
        private Transform _originalParent;
        private bool _wasKinematic;
        private bool _usedGravity;

        private void Awake()
        {
            if (_rayOrigin == null && Camera.main != null)
                _rayOrigin = Camera.main.transform;
        }

        public void Fire()
        {
            if (_heldBody != null)
            {
                Drop();
                return;
            }

            Transform origin = _rayOrigin != null
                ? _rayOrigin
                : Camera.main != null ? Camera.main.transform : transform;

            if (!Physics.Raycast(origin.position, origin.forward, out RaycastHit hit,
                    _pickupDistance, _pickupLayerMask, QueryTriggerInteraction.Ignore))
                return;

            Rigidbody body = hit.rigidbody != null
                ? hit.rigidbody
                : hit.collider.GetComponentInParent<Rigidbody>();

            if (body == null)
                return;

            PickUp(body);
        }

        private void PickUp(Rigidbody body)
        {
            _heldBody = body;
            _originalParent = body.transform.parent;
            _wasKinematic = body.isKinematic;
            _usedGravity = body.useGravity;

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.useGravity = false;
            body.isKinematic = true;
        }

        private void FixedUpdate()
        {
            if (_heldBody == null)
                return;

            Transform origin = _rayOrigin != null
                ? _rayOrigin
                : Camera.main != null ? Camera.main.transform : transform;

            Vector3 targetPosition = origin.position + origin.forward * _holdDistance;
            _heldBody.MovePosition(targetPosition);
            _heldBody.MoveRotation(origin.rotation);
        }

        private void Drop()
        {
            Rigidbody body = _heldBody;
            if (body == null)
                return;

            _heldBody = null;
            body.transform.SetParent(_originalParent, true);
            body.isKinematic = _wasKinematic;
            body.useGravity = _usedGravity;

            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            _originalParent = null;
        }

        private void OnDisable() => Drop();
    }
}
