using System;
using Atomic.Elements;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class StaminaInstaller : IGameEntityInstaller
    {
        [SerializeField]
        private float _maxStamina;
        public void Install(IGameEntity entity)
        {
            entity.AddStamina(new ReactiveVariable<float>(_maxStamina));
            entity.AddMaxStamina(new Const<float>(_maxStamina));
            
            entity.AddRunCommand(new Command<IGameEntity>());
            
            entity.AddBehaviour(new StaminaRecoverBehavior());
        }
    }
}