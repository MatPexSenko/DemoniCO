using System;
using System.Buffers;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public static class TargetUseCase
    {
        public static bool Raycast(
            Vector3 origin,
            Vector3 direction,
            float distance,
            LayerMask layerMask,
            out IGameEntity result,
            Predicate<IGameEntity> predicate = null
        )
        {
            ArrayPool<RaycastHit> pool = ArrayPool<RaycastHit>.Shared;
            RaycastHit[] hits = pool.Rent(16);

            try
            {
                int count = Physics.RaycastNonAlloc(
                    origin, direction, hits, distance, layerMask, QueryTriggerInteraction.Collide
                );

                float minDistance = float.MaxValue;
                result = null;

                for (int i = 0; i < count; i++)
                {
                    RaycastHit hit = hits[i];
                    if (hit.distance >= minDistance)
                        continue;

                    // Работает и для дочерних коллайдеров с MonoEntityProxy
                    if (!hit.collider.TryGetComponent(out IGameEntity other))
                        continue;

                    // if (predicate != null && !predicate.Invoke(other))
                    //     continue;

                    result = other;
                    minDistance = hit.distance;
                }

                return result != null;
            }
            finally
            {
                pool.Return(hits, clearArray: true);
            }
        }
    }
}