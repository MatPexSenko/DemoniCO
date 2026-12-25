using System;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Game
{
    public sealed class HealthComponent
    {
        public event Action<int> OnDamaged;
        public event Action<int> OnHealed;
        public event Action OnDeath;

        private int _current;
        private int _max;

        public int Current => _current;
        public int Max => _max;
        public bool IsAlive => _current > 0;

        public HealthComponent(int maxHealth)
        {
            if (maxHealth <= 0)
                throw new ArgumentException("Max health must be greater than zero.");

            _max = maxHealth;
            _current = maxHealth;
        }

#if UNITY_EDITOR
        internal void SetCurrentForDebug(int value)
        {
            int target = Mathf.Clamp(value, 0, _max);
            if (target < _current)
            {
                TakeDamage(_current - target);
            }
            else if (target > _current)
            {
                _current = target;
                OnHealed?.Invoke(_current);
            }
        }

        internal void SetMaxForDebug(int value)
        {
            _max = Math.Max(1, value);
            SetCurrentForDebug(_current);
        }
#endif

        public void TakeDamage(int damage)
        {
            if (!IsAlive || damage <= 0)
                return;

            int oldValue = _current;
            _current = Math.Max(0, _current - damage);

            if (_current != oldValue)
                OnDamaged?.Invoke(_current);

            if (_current == 0)
                OnDeath?.Invoke();
        }

        public void Heal(int amount)
        {
            if (!IsAlive || amount <= 0)
                return;

            int oldValue = _current;
            _current += Math.Min(amount, _max - _current);

            if (_current != oldValue)
                OnHealed?.Invoke(_current);
        }

        public void RestoreFull()
        {
            if (!IsAlive)
                return;

            _current = _max;
            OnHealed?.Invoke(_current);
        }
    }
}