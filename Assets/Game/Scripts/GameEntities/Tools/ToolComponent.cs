using Zenject;

namespace Game.GameEntities
{
    public sealed class ToolComponent : IInitializable
    {
        private WeaponTool _toolPrefab;
        
        private readonly HealthComponent _healthComponent;
        
        public ToolComponent(HealthComponent healthComponent, FireComponent fireComponent)
        {
            _healthComponent = healthComponent;
        }

        public void Initialize()
        {
            
        }
    }
}