using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GameEntity), typeof(DraggableInstaller), typeof(CollisionObserver))]
    public sealed class FragileInstaller : MonoInstaller
    {
        [SerializeField, Min(0.1f)] private float _breakHeight = 1.5f;
        [SerializeField] private SpawnTrashOnBreakComponent.Settings _debris = new();

        public override void InstallBindings()
        {
            Container.Bind<CollisionObserver>().FromInstance(GetComponent<CollisionObserver>());
            Container.Bind<FragileComponent>().AsSingle();
            Container.BindInterfacesAndSelfTo<FallComponent>().AsSingle().WithArguments(_breakHeight);
            if (!Container.HasBinding<TrashFactory>())
                Container.Bind<TrashFactory>().AsSingle();
            Container.BindInterfacesTo<RemoveBrokenComponent>().AsSingle().WithArguments(gameObject);
            Container.BindInterfacesTo<SpawnTrashOnBreakComponent>().AsSingle().WithArguments(_debris, gameObject);
        }
    }
}
