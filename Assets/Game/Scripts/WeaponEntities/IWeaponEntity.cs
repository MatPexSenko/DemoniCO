namespace Game.WeaponEntities
{
    public interface IWeaponEntity
    {
        WeaponType Slot { get; }

        T Get<T>() where T : class;

        bool TryGet<T>(out T component) where T : class;

        bool Has<T>() where T : class;

        void PrimaryFire();

        void SecondaryFire();

        void Select();

        void Deselect();
    }
}