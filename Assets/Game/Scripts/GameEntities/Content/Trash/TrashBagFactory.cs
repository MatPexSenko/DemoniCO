using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class TrashBagFactory
    {
        private readonly SceneContextRegistry _scenes;
        private readonly Transform _player;
        private readonly Collider[] _overlaps = new Collider[32];

        public TrashBagFactory(SceneContextRegistry scenes, Transform player)
        {
            _scenes = scenes;
            _player = player;
        }

        public bool TrySpawn(GameEntity prefab, Transform origin, float impulse)
        {
            if (!prefab.TryGetComponent<Rigidbody>(out _) ||
                !prefab.TryGetComponent<SphereCollider>(out var shape)) return false;

            // Sweep the volume from the camera to the release point, ignoring the owner's capsule.
            const float distance = 1.15f;
            Vector3 position = origin.position + origin.forward * distance;
            int count = Physics.OverlapCapsuleNonAlloc(origin.position, position, shape.radius, _overlaps,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (count == _overlaps.Length) return false;
            for (int i = 0; i < count; ++i)
                if (!_overlaps[i].transform.IsChildOf(_player)) return false;

            var container = _scenes.GetContainerForScene(_player.gameObject.scene);
            var bag = container.InstantiatePrefabForComponent<GameEntity>(
                prefab, position, Quaternion.identity, null);
            bag.GetComponent<Rigidbody>().AddForce(origin.forward * impulse + Vector3.up,
                ForceMode.Impulse);
            return true;
        }
    }
}
