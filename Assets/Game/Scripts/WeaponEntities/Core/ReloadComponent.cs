namespace Game.WeaponEntities
{
    public sealed class ReloadComponent : WeaponComponent.IAction
    {
        private readonly ResourceComponent _resource;

        public ReloadComponent(ResourceComponent resource)
        {
            _resource = resource;
        }

        public bool CanExecute()
        {
            return !_resource.IsFull;
        }

        public void Execute()
        {
            _resource.Refill();
        }
    }
}
