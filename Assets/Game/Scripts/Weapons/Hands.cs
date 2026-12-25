using Game.GameEntities;
using UnityEngine;
using UnityEngine.XR;

namespace Game
{
    public class Hands : WeaponTool
    {
        // [SerializeField, Min(0f)] private float _pickupDistance = 5f;
        // [SerializeField, Min(0f)] private float _holdDistance = 4f;
        // [SerializeField, Min(0f)] private float _followSpeed = 5f;
        // [SerializeField, Min(0f)] private float _blockedDropDistance = 2f;
        //
        // private const float CollisionGap = 0.02f;
        // private const float MaxReleaseSpeed = 25f;
        //
        // private Rigidbody _heldBody;
        // private Vector3 _dragVelocity;
        // private bool _wasKinematic;
        // private bool _usedGravity;
        //
        // public override ToolSlot Slot => ToolSlot.HandsSlot;
        //
        // public override void Use() => Fire();
        //
        // public void Fire()
        // {
        //     if (_heldBody != null)
        //     {
        //         Drop();
        //         return;
        //     }
        //
        //     Transform origin = GetAimOrigin();
        //
        //     if (!Physics.Raycast(origin.position, origin.forward, out RaycastHit hit,
        //             _pickupDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        //         return;
        //
        //     var entity = hit.collider.GetComponentInParent<GameEntity>();
        //     if (entity == null || !entity.Initialized)
        //         return;
        //
        //     if (!hit.collider.CompareTag("Draggable") && !entity.CompareTag("Draggable"))
        //         return;
        //
        //     if (!entity.TryGet<RigidBodyComponent>(out var rigidBody) || rigidBody.DragBody == null)
        //         return;
        //
        //     PickUp(rigidBody.DragBody);
        // }
        //
        // private void PickUp(Rigidbody body)
        // {
        //     _heldBody = body;
        //     _dragVelocity = Vector3.zero;
        //     _wasKinematic = body.isKinematic;
        //     _usedGravity = body.useGravity;
        //
        //     if (!body.isKinematic)
        //     {
        //         body.linearVelocity = Vector3.zero;
        //         body.angularVelocity = Vector3.zero;
        //     }
        //
        //     body.useGravity = false;
        //     body.isKinematic = true;
        // }
        //
        // private void FixedUpdate()
        // {
        //     Rigidbody body = _heldBody;
        //     if (body == null)
        //         return;
        //
        //     Transform origin = GetAimOrigin();
        //     float dt = Time.fixedDeltaTime;
        //
        //     Vector3 current = body.position;
        //     Vector3 target = origin.position + origin.forward * _holdDistance;
        //     Vector3 next = Vector3.Lerp(current, target, dt * _followSpeed);
        //     Vector3 movement = next - current;
        //     float distance = movement.magnitude;
        //
        //     if (distance < 0.001f)
        //     {
        //         _dragVelocity = Vector3.zero;
        //         return;
        //     }
        //
        //     Vector3 direction = movement / distance;
        //
        //     if (body.SweepTest(direction, out RaycastHit hit, distance,
        //             QueryTriggerInteraction.Ignore))
        //     {
        //         float allowedDistance = Mathf.Max(0f, hit.distance - CollisionGap);
        //         next = current + direction * allowedDistance;
        //
        //         if (Vector3.Distance(next, target) >= _blockedDropDistance)
        //         {
        //             Release(inheritVelocity: false);
        //             return;
        //         }
        //     }
        //
        //     Vector3 stepVelocity = (next - current) / dt;
        //     _dragVelocity = Vector3.Lerp(_dragVelocity, stepVelocity, 0.5f);
        //     body.MovePosition(next);
        // }
        //
        // public override void Drop() => Release(inheritVelocity: true);
        //
        // private void Release(bool inheritVelocity)
        // {
        //     Rigidbody body = _heldBody;
        //     _heldBody = null;
        //
        //     if (body != null)
        //     {
        //         body.isKinematic = _wasKinematic;
        //         body.useGravity = _usedGravity;
        //
        //         if (!body.isKinematic)
        //         {
        //             body.linearVelocity = inheritVelocity
        //                 ? Vector3.ClampMagnitude(_dragVelocity, MaxReleaseSpeed)
        //                 : Vector3.zero;
        //
        //             body.angularVelocity = Vector3.zero;
        //         }
        //     }
        //
        //     _dragVelocity = Vector3.zero;
        // }
        //
        // private Transform GetAimOrigin()
        // {
        //     Camera camera = Camera.main;
        //     return camera != null ? camera.transform : transform;
        // }
        //
        // private void OnDisable() => Release(inheritVelocity: false);
        public override WeaponType Slot { get; }
        public override void Use()
        {
            var origin = Camera.main.transform;

            if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit,
                    3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.TryGetComponent(out GameEntity entity) &&
                    entity.TryGet<HealthComponent>(out var health) && entity.TryGet<TeamComponent>(out var team) 
                    && team.Team==TeamType.ENEMIES)
                {
                    health.TakeDamage(67);
                    Debug.Log("Hit");
                }
            }
        }
    }
}