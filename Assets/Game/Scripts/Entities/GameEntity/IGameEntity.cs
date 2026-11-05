using Atomic.Entities;

namespace Game
{
    public interface IGameEntity : IEntity
    {
    }
    
    [EntityDomainBehaviours(typeof(IGameEntity))]
    public static class GameDomain
    {
    }
    
    public interface IGameEntityInstaller : IEntityInstaller<IGameEntity>
    {
    }
    
    public abstract class GameEntityInstaller : MonoEntityInstaller<IGameEntity>
    {
    }
}