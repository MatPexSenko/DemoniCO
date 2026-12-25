using System;
using UnityEngine;

namespace Game.GameEntities
{
    public class FireComponent
    {
        private readonly Transform _firePoint;
        private ICondition _condition;
        
        public event Action OnFire;
        
        private readonly WeaponInventoryComponent _weaponInventoryComponent;

        public FireComponent(Transform firePoint, WeaponInventoryComponent weaponInventoryComponent)
        {
            _firePoint = firePoint;
            _weaponInventoryComponent = weaponInventoryComponent;
        }
        
        public interface ICondition
        {
            bool Evaluate();
        }
        
        public void SetCondition(ICondition condition)
        {
            _condition = condition;
        }
        
        public Transform GetFirePoint() => _firePoint;

        public void Fire()
        {
            if (_condition?.Evaluate() == true)
            {
                _weaponInventoryComponent.ActiveTool?.PrimaryFire();
                OnFire?.Invoke();
            }
        }

        public void SecondaryFire()
        {
            if (_condition?.Evaluate() == true)
            {
                _weaponInventoryComponent.ActiveTool?.SecondaryFire();
            }
                
        }
    }
}
