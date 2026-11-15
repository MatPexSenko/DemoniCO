using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
   public static class WeaponUseCase
    {
        public static void FireWithWeapon(this IGameEntity entity)
        {
            entity.GetActiveSlot().Value?.Fire();
        }
        
        public static bool PickUpWeapon(this IGameEntity character, IGameEntity pickUp)
        {
            IVariable<IWeaponEntity> weaponVariable = character.GetWeapon();
            
            if (weaponVariable.Value != null)
                return false;

            //WeaponEntity weaponPrefab = pickUp.GetWeaponPrefab();
            //Transform transform = character.GetTransform();

            WeaponEntity weapon = pickUp.GetWeaponPrefab();

            weapon.Install();

            weapon.GetOwner().Value = character;

            weaponVariable.Value = weapon;
            return true;
        }
    }
}