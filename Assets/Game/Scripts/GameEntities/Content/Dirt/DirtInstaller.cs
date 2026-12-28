using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GameEntity), typeof(MeshCollider))]
    public sealed class DirtInstaller : MonoInstaller
    {
        [SerializeField] private Texture2D _dirtShape;
        [SerializeField, Range(1, 100)] private int _cleanPercent = 90;

        public override void InstallBindings()
        {
            Container.Bind<TransformComponent>().AsSingle().WithArguments(transform);
            Container.BindInterfacesAndSelfTo<DirtMaskComponent>().AsSingle().WithArguments(_dirtShape);
            Container.Bind<DirtComponent>().AsSingle().WithArguments(_cleanPercent);
            Container.BindInterfacesTo<RemoveCleanedDirtComponent>().AsSingle().WithArguments(gameObject);
        }
    }
}
