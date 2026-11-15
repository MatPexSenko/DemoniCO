using UnityEngine;

namespace Game
{
    public static class HandsUseCases
    {
        public static void RayAction(Vector3 position, Vector3 direction, float distance, LayerMask layerMask,
            IGameEntity owner)
        {
            if (owner.GetDragItem().Value != null)
            {
                Drop(owner);
                return;
            }
            
            if (!Physics.Raycast(position, direction, out RaycastHit hit, distance, layerMask))
                return;
            
            if (hit.collider.gameObject.TryGetComponent<IGameEntity>(out var entity) && entity.HasDraggableTag())
            {
                Grab(owner, entity);
                return;
            }
            Debug.Log("Удар");
        }
        
        public static bool Drop(this IGameEntity holder)
        {
            IGameEntity item = holder.GetDragItem().Value;
            if (item == null)
                return false;

            item.GetInteractor().Value = null;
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

        public static void Grab(this IGameEntity character, IGameEntity item)
        {
            if (item != null)
            {
                item.GetDragCommand().Invoke(character);
            }
        }
        
        public static bool IsDragable(this IGameEntity entity) => entity.HasDraggableTag();
    }
}