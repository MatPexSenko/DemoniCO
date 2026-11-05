
namespace Modules.Equipments
{
    public interface IEquipmentSlotObserver<in K, in T>
    {
        void OnStateChanged(K key, T value, bool occupied);
    }
}