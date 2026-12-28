using Game.WeaponEntities;
using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GameEntity), typeof(DraggableInstaller))]
    public sealed class BucketInstaller : MonoInstaller
    {
        [SerializeField, Min(1)] private int _maxUses = 4;
        [SerializeField, Range(1f, 180f)] private float _spillAngle = 50f;

        public override void InstallBindings()
        {
            Container.Bind<ResourceComponent>().AsSingle().WithArguments(_maxUses);
            Container.BindInterfacesAndSelfTo<SpillComponent>().AsSingle().WithArguments(_spillAngle);
            Container.Bind<WashComponent>().AsSingle();
        }
    }
}
