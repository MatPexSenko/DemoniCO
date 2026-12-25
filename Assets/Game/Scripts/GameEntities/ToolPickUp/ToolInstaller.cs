using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class ToolInstaller : MonoInstaller
    {
        [SerializeField]
        private int _maxHealth = 100_000;
        
        [SerializeField]
        private WeaponTool _tool;
        
        [SerializeField]
        private GameEntity _toolPickUpPrefab;
        
        public override void InstallBindings()
        {
            this.Container.BindInterfacesAndSelfTo<ToolPrefabComponent>().AsSingle().WithArguments(_toolPickUpPrefab);
        }
    }
}