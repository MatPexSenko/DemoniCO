using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GameEntity), typeof(Rigidbody))]
    public sealed class DraggableInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            if (!Container.HasBindingId(typeof(TransformComponent), null, InjectSources.Local))
                Container.Bind<TransformComponent>().AsSingle().WithArguments(transform);

            Container.Bind<RigidBodyComponent>()
                .AsSingle()
                .WithArguments(GetComponent<Rigidbody>());
        }
    }
}
