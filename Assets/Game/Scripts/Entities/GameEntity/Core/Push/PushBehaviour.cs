// using Atomic.Entities;
// using Game;
// using UnityEngine;
//
// public partial class CharacterInstaller
// {
//     public sealed class PushBehaviour : IGameEntityInit, IGameEntityFixedTick
//     {
//         private IGameEntity _entity;
//         private const float PushPower = 5f;
//
//         public void Init(IGameEntity entity) => _entity = entity;
//
//         public void FixedTick(IGameEntity entity, float deltaTime)
//         {
//             Rigidbody body = entity.GetRigidBody();
//             Vector3 dir = entity.GetMoveDirection(); // ваше направление движения
//
//             if (dir == Vector3.zero) return;
//
//             if (body.SweepTest(dir, out RaycastHit hit, 0.1f))
//             {
//                 Rigidbody other = hit.rigidbody;
//                 if (other != null && !other.isKinematic)
//                 {
//                     Vector3 push = new Vector3(dir.x, 0, dir.z).normalized;
//                     other.AddForce(push * PushPower, ForceMode.Impulse);
//                 }
//             }
//         }
//     }
// }