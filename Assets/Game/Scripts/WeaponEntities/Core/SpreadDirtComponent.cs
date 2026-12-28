using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class SpreadDirtComponent
    {
        private readonly DirtFactory _factory;
        private readonly GameEntity _prefab;
        private readonly int _surfaceMask;

        public SpreadDirtComponent(DirtFactory factory, GameEntity prefab, int surfaceMask)
        {
            _factory = factory;
            _prefab = prefab;
            _surfaceMask = surfaceMask;
        }

        public void Spread(RaycastHit hit)
        {
            var surface = hit.collider;
            if (!_prefab || (_surfaceMask & (1 << surface.gameObject.layer)) == 0)
                return;

            if (surface.attachedRigidbody || surface.CompareTag("Draggable") ||
                surface.GetComponentInParent<GameEntity>())
                return;

            _factory.Create(_prefab, hit);
        }
    }
}
