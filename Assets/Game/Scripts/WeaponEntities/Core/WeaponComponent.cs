using System;

namespace Game.WeaponEntities
{
    public sealed class WeaponComponent
    {
        public interface IAction
        {
            bool CanExecute();
            void Execute();
        }

        private IAction _primary;
        private IAction _secondary;

        public event Action OnSelected;
        public event Action OnDeselected;

        public void SetPrimary(IAction action)
        {
            _primary = action;
        }

        public void SetSecondary(IAction action)
        {
            _secondary = action;
        }

        public void PrimaryFire()
        {
            if (_primary != null && _primary.CanExecute())
                _primary.Execute();
        }

        public void SecondaryFire()
        {
            if (_secondary != null && _secondary.CanExecute())
                _secondary.Execute();
        }

        public void Select() => OnSelected?.Invoke();

        public void Deselect() => OnDeselected?.Invoke();
    }
}