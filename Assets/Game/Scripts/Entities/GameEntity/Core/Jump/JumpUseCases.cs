using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public static class JumpUseCases
    {
        public static void Jump(this IGameEntity entity, float JumpPower)
        {
            entity.GetVerticalSpeed().Value += JumpPower;
        }
    }
}