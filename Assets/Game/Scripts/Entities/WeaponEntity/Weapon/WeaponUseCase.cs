using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
   public static class WeaponUseCase
    {
        
        public static void FireWithWeapon(this IGameEntity entity)
        {
            entity.GetWeapon().Value?.Fire();
        }
        
        public static bool PickUpWeapon(this IGameEntity character, IGameEntity pickUp)
        {
            IVariable<IWeaponEntity> weaponVariable = character.GetWeapon();
            
            if (weaponVariable.Value != null)
                return false;

            //WeaponEntity weaponPrefab = pickUp.GetWeaponPrefab();
            //Transform transform = character.GetTransform();

            WeaponEntity weapon = pickUp.GetWeaponPrefab();

            weapon.GetOwner().Value = character;

            weaponVariable.Value = weapon;
            Debug.Log("Выключил");
            return true;
        }
    }
}