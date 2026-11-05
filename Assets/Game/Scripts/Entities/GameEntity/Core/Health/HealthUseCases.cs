using Atomic.Entities;

namespace Game
{
    public static class HealthUseCases
    {
        public static bool IsHealthExist(this IGameEntity entity)
        {
            return entity.GetHealth().Value > 0;
        }
    }
}