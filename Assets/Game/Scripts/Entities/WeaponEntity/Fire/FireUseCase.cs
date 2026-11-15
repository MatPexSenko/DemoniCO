namespace Game
{
    public static class FireUseCase
    {
        public static void Fire(this IWeaponEntity weapon)
        {
           weapon.GetFireCommand().Invoke();
        }
    }
}