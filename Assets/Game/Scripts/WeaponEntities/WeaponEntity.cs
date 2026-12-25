using System;
using System.Collections.Generic;

namespace Game.WeaponEntities
{
    public sealed class WeaponEntity : IWeaponEntity
    {
        private readonly Dictionary<Type, object> _components = new();

        private readonly WeaponComponent _weaponComponent;

        private bool _isSelected;

#if UNITY_EDITOR
        internal bool IsSelectedForDebug => _isSelected;
#endif

        public WeaponType Slot { get; }

        public WeaponEntity(WeaponType slot)
        {
            Slot = slot;

            _weaponComponent = new WeaponComponent();

            Add(_weaponComponent);
        }

        public T Add<T>(T component) where T : class
        {
            if (component == null)
                throw new ArgumentNullException(nameof(component));

            _components.Add(typeof(T), component);

            return component;
        }

        public T Get<T>() where T : class
        {
            return (T)_components[typeof(T)];
        }

        public bool TryGet<T>(out T component) where T : class
        {
            if (_components.TryGetValue(typeof(T), out var value))
            {
                component = (T)value;
                return true;
            }

            component = null;
            return false;
        }

        public bool Has<T>() where T : class
        {
            return _components.ContainsKey(typeof(T));
        }

        public void PrimaryFire()
        {
            if (_isSelected)
                _weaponComponent.PrimaryFire();
        }

        public void SecondaryFire()
        {
            if (_isSelected)
                _weaponComponent.SecondaryFire();
        }

        public void Select()
        {
            if (_isSelected)
                return;

            _isSelected = true;

            _weaponComponent.Select();
        }

        public void Deselect()
        {
            if (!_isSelected)
                return;

            _isSelected = false;

            _weaponComponent.Deselect();
        }
    }
}
