using System;
using Game.GameEntities;
using UnityEngine;
using Zenject;

namespace Game.PreAlpha
{
    [DisallowMultipleComponent]
    public sealed class CleanlinessInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<CleanlinessManager>().AsSingle();

            Container.Bind<TrashFactory>().AsSingle();

            // Register targets as their GameEntity contexts are built, including runtime spawns.
            Container.Bind<IDisposable>().To<CleanlinessTarget>().AsSingle()
                .MoveIntoAllSubContainers().NonLazy();
        }

        private sealed class CleanlinessTarget : IDisposable
        {
            private readonly CleanlinessManager _manager;
            private readonly CollectableComponent _trash;
            private readonly DirtComponent _dirt;

            public CleanlinessTarget(CleanlinessManager manager, TrashFactory factory,
                [Inject(Optional = true, Source = InjectSources.Local)] CollectableComponent trash,
                [Inject(Optional = true, Source = InjectSources.Local)] DirtComponent dirt)
            {
                _manager = manager;
                _trash = trash;
                _dirt = dirt;

                if (_trash != null && !_trash.IsCollected)
                {
                    if (!factory.PreparingDebris) _manager.RegisterTrash();
                    _trash.Respawned += _manager.RegisterTrash;
                    _trash.Collected += _manager.CollectTrash;
                }

                if (_dirt != null && !_dirt.IsCleaned)
                {
                    _manager.RegisterDirt();
                    _dirt.OnCleaned += _manager.CleanDirt;
                }
            }

            public void Dispose()
            {
                if (_trash != null)
                {
                    _trash.Respawned -= _manager.RegisterTrash;
                    _trash.Collected -= _manager.CollectTrash;
                }
                if (_dirt != null) _dirt.OnCleaned -= _manager.CleanDirt;
            }
        }
    }
}
