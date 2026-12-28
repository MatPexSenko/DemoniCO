using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    [RequireComponent(typeof(GameEntity), typeof(TrashView))]
    public sealed class TrashInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<CollectableComponent>().AsSingle().WithArguments(transform);
            if (!Container.HasBindingId(typeof(TransformComponent), null, InjectSources.Local))
                Container.Bind<TransformComponent>().AsSingle().WithArguments(transform);
        }
    }
}
