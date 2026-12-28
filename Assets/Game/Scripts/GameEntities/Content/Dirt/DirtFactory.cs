using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class DirtFactory
    {
        private readonly SceneContextRegistry _scenes;

        public DirtFactory(SceneContextRegistry scenes)
        {
            _scenes = scenes;
        }

        public GameEntity Create(GameEntity prefab, RaycastHit surface)
        {
            var container = _scenes.GetContainerForScene(surface.collider.gameObject.scene);
            var rotation = Quaternion.FromToRotation(Vector3.forward, -surface.normal) *
                           Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.forward);
            return container.InstantiatePrefabForComponent<GameEntity>(
                prefab, surface.point + surface.normal * 0.005f, rotation, null);
        }
    }
}
