using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class WeaponInstaller : MonoInstaller
    {
        [SerializeField]
        private Transform _transform;

        [SerializeField]
        private int _maxHealth = 100;
        
        [SerializeField]
        private Rigidbody _rigidbody;
        
        [SerializeField]
        private WeaponTool _toolPrefab;
        
        [SerializeField]
        private WeaponType weaponType;
        
        public override void InstallBindings()
        {
            this.Container.BindInterfacesAndSelfTo<TransformComponent>().AsSingle().WithArguments(_transform);
            this.Container.BindInterfacesAndSelfTo<ToolPrefabComponent>().AsSingle().WithArguments(_toolPrefab);
            this.Container.Bind<RigidBodyComponent>().To<RigidBodyComponent>().AsSingle().WithArguments(_rigidbody);
        }
    }
}