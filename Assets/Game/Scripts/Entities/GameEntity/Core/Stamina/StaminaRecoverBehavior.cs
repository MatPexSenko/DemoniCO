using System;
using Atomic.Elements;

namespace Game
{
    public  sealed class StaminaRecoverBehavior : IGameEntityInit, IGameEntityFixedTick
    {
        private IVariable<float> _stamina;
        public void Init(IGameEntity entity)
        {
            _stamina = entity.GetStamina();
        }

        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            _stamina.Value = Math.Min(_stamina.Value + deltaTime, entity.GetMaxStamina().Value);
        }
    }
}