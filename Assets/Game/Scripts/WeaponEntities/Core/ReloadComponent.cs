namespace Game.WeaponEntities
{
    public sealed class ReloadComponent : WeaponComponent.IAction
    {
        private readonly AmmoComponent _ammo;

        public ReloadComponent(AmmoComponent ammo)
        {
            _ammo = ammo;
        }

        public bool CanExecute()
        {
            return !_ammo.IsFull;
        }

        public void Execute()
        {
            _ammo.Reload();
        }
    }
}