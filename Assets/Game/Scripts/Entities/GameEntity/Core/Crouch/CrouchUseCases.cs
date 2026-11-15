using Atomic.Entities;

namespace Game
{
    public static class CrouchUseCases
    {
        public static void Crouch(this IGameEntity entity, bool health)
        {
            entity.GetIsCrouch().Value = health;
            
            entity.GetCharacterController().height = health ? 0.5f : 1.5f;
        }
    }
}