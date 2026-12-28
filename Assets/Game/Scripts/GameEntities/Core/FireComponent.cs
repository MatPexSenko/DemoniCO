using System;
using UnityEngine;
using Game.WeaponEntities;

namespace Game.GameEntities
{
    public class FireComponent : Zenject.ITickable, IDisposable
    {
        private readonly Transform _firePoint;
        private ICondition _condition;
        
        public event Action OnFire;
        
        private readonly WeaponInventoryComponent _weaponInventoryComponent;
        private readonly DragComponent _drag;
        private WeaponComponent _active;
        private int _pressedFrame;
        private bool CanFire => !_drag.IsHolding && _condition?.Evaluate() == true;

        public FireComponent(Transform firePoint, WeaponInventoryComponent weaponInventoryComponent, DragComponent drag)
        {
            _drag = drag;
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
            var tool = _weaponInventoryComponent.ActiveTool;
            if (!CanFire || tool == null || !tool.PrimaryFire()) return;

            var action = tool.Get<WeaponComponent>();
            Track(action);
            if (!action.UsesHold) OnFire?.Invoke();
        }

        private void Track(WeaponComponent action)
        {
            _active = action.IsHolding || action.IsPending ? action : null;
            _pressedFrame = Time.frameCount;
        }

        public void Tick()
        {
            if (_active == null) return;
            if (!CanFire || (!_active.IsHolding && !_active.IsPending))
            {
                CancelFire();
                return;
            }
            if (Time.frameCount != _pressedFrame && _active.Tick(Time.deltaTime))
                OnFire?.Invoke();
        }

        public void ReleaseFire()
        {
            _active?.EndPrimary(!CanFire);
            if (_active?.IsPending != true) _active = null;
        }

        public void CancelFire()
        {
            _active?.EndPrimary(true);
            _active = null;
        }

        public void Dispose() => CancelFire();

        public void SecondaryFire()
        {
            var tool = _weaponInventoryComponent.ActiveTool;
            if (_condition?.Evaluate() != true || tool == null || !tool.SecondaryFire()) return;

            var action = tool.Get<WeaponComponent>();
            Track(action);
            if (action.HasTimedSecondary) OnFire?.Invoke();
        }
    }
}
