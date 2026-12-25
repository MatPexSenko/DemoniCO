namespace Game.WeaponEntities
{
    public sealed class WeaponTypeComponent
    {
        public WeaponType Type { get; private set; }
        

        public WeaponTypeComponent(WeaponType type)
        {
            Type = type;
        }
    }
}