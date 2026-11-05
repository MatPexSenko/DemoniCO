using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class CrouchInstaller : IGameEntityInstaller
    {
        public void Install(IGameEntity entity)
        {
            entity.AddIsCrouch(new Variable<bool>(false));
            
            entity.AddCrouchRequest(new Request());
            entity.AddCrouchCondition(new AndExpression());
            entity.AddCrouchAction(new CompositeAction<bool>());
            
            
            entity.GetCrouchCondition().Add(entity.GetIsCrouch());
            entity.GetCrouchAction().Add(entity.Crouch);
            
            entity.AddBehaviour<CrouchBehavior>();
        }
    }
}