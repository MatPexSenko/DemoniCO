using Atomic.Entities;

namespace Game
{
    public interface IWeaponEntity : IEntity
    {
    }
    
    [EntityDomainBehaviours(typeof(IWeaponEntity))]
    public static class WeaponDomain
    {
    }
    
    public interface IWeaponEntityInstaller : IEntityInstaller<IWeaponEntity>
    {
    }
    
    public abstract class WeaponEntityInstaller : MonoEntityInstaller<IWeaponEntity>
    {
    }
}