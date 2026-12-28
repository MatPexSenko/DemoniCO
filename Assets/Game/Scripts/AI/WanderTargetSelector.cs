using Modules.AI;
using UnityEngine;

namespace Game.AI
{
    [DisallowMultipleComponent, RequireComponent(typeof(Blackboard))]
    public sealed class WanderTargetSelector : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float _radius = 6f;
        [SerializeField, Min(0.1f)] private float _minDistance = 1.5f;
        [SerializeField] private LayerMask _groundMask = 1;
        [SerializeField] private LayerMask _obstacles = Physics.DefaultRaycastLayers;

        private Blackboard _board;
        private CharacterController _controller;

        private void Awake()
        {
            _board = GetComponent<Blackboard>();
            _controller = GetComponentInParent<CharacterController>();
            _board.SetPrimitiveValue(EnemyBlackboard.WanderOrigin, _controller.transform.position);
        }

        public bool TryChooseTarget()
        {
            var origin = _board.GetValue(EnemyBlackboard.WanderOrigin);
            var bounds = _controller.bounds;
            for (int i = 0; i < 12; i++)
            {
                var offset = Random.insideUnitCircle * _radius;
                var point = origin + new Vector3(offset.x, 0f, offset.y);
                var direction = point - bounds.center;
                direction.y = 0f;
                float distance = direction.magnitude;
                if (distance < Mathf.Max(_minDistance, bounds.extents.x)) continue;

                if (!TryFindGround(point, out var ground)) continue;
                if (Physics.SphereCast(bounds.center + Vector3.up * 0.1f, bounds.extents.x,
                        direction / distance, out _, distance, _obstacles, QueryTriggerInteraction.Ignore))
                    continue;

                _board.SetPrimitiveValue(EnemyBlackboard.MoveTarget, ground);
                return true;
            }
            return false;
        }

        public bool HasGroundAhead(Vector3 direction)
        {
            var bounds = _controller.bounds;
            return TryFindGround(bounds.center + direction * (bounds.extents.x + 0.2f), out _);
        }

        private bool TryFindGround(Vector3 point, out Vector3 ground)
        {
            var bounds = _controller.bounds;
            point.y = bounds.min.y + _controller.stepOffset + _controller.skinWidth;
            bool hitGround = Physics.Raycast(point, Vector3.down, out var hit,
                2f * (_controller.stepOffset + _controller.skinWidth), _groundMask, QueryTriggerInteraction.Ignore);
            ground = hit.point;
            return hitGround && !hit.rigidbody && hit.normal.y >= Mathf.Cos(_controller.slopeLimit * Mathf.Deg2Rad);
        }
    }
}
