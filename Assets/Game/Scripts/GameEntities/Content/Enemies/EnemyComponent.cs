using System;
using Sirenix.OdinInspector;
using Zenject;

namespace Game.GameEntities
{
    [Serializable]
    public sealed class EnemyComponent : IInitializable, CharacterMotor.ICondition
    {
        private readonly HealthComponent _healthComponent;
        private readonly CharacterMotor _moveComponent;

        public EnemyComponent(HealthComponent healthComponent, CharacterMotor moveComponent)
        {
            _healthComponent = healthComponent;
            _moveComponent = moveComponent;
        }

        void IInitializable.Initialize()
        {
            _moveComponent.SetCondition(this);
        }

        bool CharacterMotor.ICondition.Evaluate() => _healthComponent.IsAlive;
    }
}