using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public static class MoveUseCases
    {
        public static void MoveStep(this IGameEntity entity, Vector3 direction, float deltatime)
        {
            entity.MoveStep(direction,entity.GetMoveSpeed().Value, deltatime);
        }
        
        public static void MoveStep(this IGameEntity entity, Vector3 direction, float speed, float deltaTime)
        {
            CharacterController characterController = entity.GetCharacterController();
            direction.y = -0.01f; // Костыль!
            characterController.Move(direction.normalized * speed * deltaTime);
        }
    }
}


