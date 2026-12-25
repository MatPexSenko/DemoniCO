using System;
using Sirenix.OdinInspector;
using Zenject;

namespace Game.GameEntities
{
    [Serializable]
    public sealed class CharacterComponent : IInitializable, CharacterMotor.ICondition, FireComponent.ICondition
    {
        private readonly HealthComponent _healthComponent;
        private readonly CharacterMotor _moveComponent;
        private readonly FireComponent _fireComponent;
        

        public CharacterComponent(HealthComponent healthComponent, CharacterMotor moveComponent, FireComponent fireComponent)
        {
            _healthComponent = healthComponent;
            _moveComponent = moveComponent;
            _fireComponent = fireComponent;
        }

        void IInitializable.Initialize()
        {
            _moveComponent.SetCondition(this);
            _fireComponent.SetCondition(this);
        }

        bool CharacterMotor.ICondition.Evaluate() => _healthComponent.IsAlive;
        
        bool FireComponent.ICondition.Evaluate() => _healthComponent.IsAlive;
    }
}