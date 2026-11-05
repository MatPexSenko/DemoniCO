using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public sealed class CharacterJumpInstaller : IGameEntityInstaller
    {
        public void Install(IGameEntity entity)
        {
            entity.AddJumpRequest(new Request());
            entity.AddJumpCondition(new AndExpression());
            entity.AddJumpAction(new CompositeAction<float>());
        
            entity.GetJumpCondition().Add(() => entity.GetCharacterController().isGrounded);
            entity.GetJumpCondition().Add(() => entity.IsHealthExist());
        
            entity.GetJumpAction().Add(entity.Jump);
            entity.GetJumpAction().Add((_) => Debug.Log("Я пидорас"));
        
            entity.AddBehaviour<JumpRequestBehavior>();
        }
    }
}