using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class TrashFactory
    {
        private readonly SceneContextRegistry _scenes;

        public TrashFactory(SceneContextRegistry scenes) => _scenes = scenes;

        public GameEntity Create(GameEntity prefab, GameObject source, Vector3 position, Quaternion rotation)
        {
            var container = _scenes.GetContainerForScene(source.scene);
            return container.InstantiatePrefabForComponent<GameEntity>(prefab, position, rotation, null);
        }
    }
}
