using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public static class InteractUseCases
    {
        public static void CastRay(Vector3 position, Vector3 direction, float distance, LayerMask layerMask,
            int damage)
        {
            if (!Physics.Raycast(position, direction, out RaycastHit hit, distance, layerMask))
                return;
            
            Interact(hit.collider);
        }
        public static bool Interact(Collider collider)
        {
            if (collider.TryGetComponent(out IGameEntity entity) && entity.HasInteractibleTag())
            {
                entity.GetInteractAction().Invoke(entity);
                return true;
            }

            return false;
        }
        
        public static void InteractWith(this IGameEntity character, IGameEntity interactible)
        {
            if (interactible != null && interactible.HasInteractibleTag() &&
                interactible.GetInteractCondition().Invoke(character))
            {
                interactible.GetInteractAction().Invoke(character);
                interactible.GetInteractEvent()?.Invoke(character);
            }
        }
        
        public static bool IsInteractible(this IGameEntity entity) => entity.HasInteractibleTag();
    }
}