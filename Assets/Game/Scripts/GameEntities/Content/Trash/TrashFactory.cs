using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    // One instance per level. Disabled debris stays in its original scene.
    public sealed class TrashFactory
    {
        internal const int MaxIdlePerPrefab = 5;
        private readonly SceneContextRegistry _scenes;
        private readonly Dictionary<GameEntity, Stack<TrashView>> _idle = new();
        internal bool PreparingDebris { get; private set; }

        public TrashFactory(SceneContextRegistry scenes) => _scenes = scenes;

        internal void Prepare(GameEntity prefab, GameObject source, int count)
        {
            if (!prefab || !prefab.TryGetComponent<TrashView>(out _)) return;
            if (!_idle.TryGetValue(prefab, out var idle))
            {
                idle = new Stack<TrashView>(MaxIdlePerPrefab);
                _idle.Add(prefab, idle);
            }

            // Prepare enough pieces for one break, shared across all matching props.
            int target = Mathf.Min(count, MaxIdlePerPrefab);
            if (idle.Count >= target) return;
            PreparingDebris = true;
            try
            {
                while (idle.Count < target)
                {
                    var entity = Instantiate(prefab, source, source.transform.position, Quaternion.identity);
                    var view = entity.GetComponent<TrashView>();
                    view.AttachPool(idle, entity);
                    entity.gameObject.SetActive(false);
                    idle.Push(view);
                }
            }
            finally { PreparingDebris = false; }
        }

        public GameEntity Create(GameEntity prefab, GameObject source, Vector3 position, Quaternion rotation)
        {
            if (!_idle.TryGetValue(prefab, out var idle))
                return Instantiate(prefab, source, position, rotation);

            while (idle.Count > 0)
            {
                var view = idle.Pop();
                if (view) return view.Spawn(position, rotation);
            }

            // Keep every piece even if several props break before cleanup.
            var entity = Instantiate(prefab, source, position, rotation);
            entity.GetComponent<TrashView>().AttachPool(idle, entity);
            return entity;
        }

        private GameEntity Instantiate(GameEntity prefab, GameObject source, Vector3 position, Quaternion rotation)
        {
            var container = _scenes.GetContainerForScene(source.scene);
            return container.InstantiatePrefabForComponent<GameEntity>(prefab, position, rotation, null);
        }
    }
}
