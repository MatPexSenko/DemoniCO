using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public static class GrabUseCases
    {
        public static bool Drop(this IGameEntity holder, Vector3 impulse = default)
        {
            IVariable<IGameEntity> hand = holder.GetDragItem();
            IGameEntity item = hand.Value;
            if (item == null)
                return false;
            
            IVariable<Transform> itemTransform = item.GetDragPosition();
            
            itemTransform.Value = null;
            holder.GetDragItem().Value = null;

            // 1. Отцепляем от руки и ставим в точку дропа
            // itemTransform.SetParent(null, worldPositionStays: true);
            // itemTransform.SetPositionAndRotation(dropPoint.position, dropPoint.rotation);
            //
            // // 2. Возвращаем коллайдеры
            // Collider[] colliders = item.GetItemColliders();
            // for (int i = 0, count = colliders.Length; i < count; i++)
            //     colliders[i].enabled = true;
            //
            // // 3. Возвращаем физику
            // Rigidbody body = item.GetItemRigidbody();
            // body.isKinematic = false;
            // body.linearVelocity = Vector3.zero;   // в Unity 2022 и старше: body.velocity
            // body.angularVelocity = Vector3.zero;
            // body.AddForce(impulse, ForceMode.Impulse);
            //
            // // 4. Освобождаем руку
            // hand.Value = null;
            return true;
        }
        
        public static void Throw(IGameEntity item, Vector3 velocity)
        {
            item.GetThrowVelocity().Value = velocity;   // сначала скорость
            item.GetDragPosition().Value = null;        // потом отпускаем
        }
    }
}