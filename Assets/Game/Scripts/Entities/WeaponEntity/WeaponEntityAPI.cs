using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [EntityExtensionsAPI]
    public static partial class WeaponEntityAPI
    {
        public static readonly TagKey<IWeaponEntity> Mop= new(nameof(Mop));
        public static readonly TagKey<IWeaponEntity> TrashBag = new(nameof(TrashBag));
        public static readonly TagKey<IWeaponEntity> Hands = new(nameof(Hands));
        
        public static readonly ValueKey<IWeaponEntity, IVariable<IGameEntity>> Owner = new(nameof(Owner));
        public static readonly ValueKey<IWeaponEntity, GameEntity> WeaponPrefab = new(nameof(WeaponPrefab));
        
        public static readonly ValueKey<IWeaponEntity, IVariable<int>> Health = new(nameof(Health));
        public static readonly ValueKey<IWeaponEntity, Const<int>> MaxHealth = new(nameof(MaxHealth));
        
        public static readonly ValueKey<IWeaponEntity, Texture2D> Brush  = new(nameof(Brush));
        
        public static readonly ValueKey<IWeaponEntity, GameEntity> TrashPrefab  = new(nameof(TrashPrefab));
        
        public static readonly ValueKey<IWeaponEntity, ICommand> FireCommand = new(nameof(FireCommand));
        
        
        
        public static readonly ValueKey<IWeaponEntity, IVariable<bool>> IsClean = new(nameof(IsClean));
        
        
        public static readonly ValueKey<IWeaponEntity, ICommand> resetCommand = new(nameof(resetCommand));
        
        //ChangeWeapon
        public static readonly ValueKey<IWeaponEntity, IRequest> ChangeWeaponRequest = new(nameof(ChangeWeaponRequest));
        public static readonly ValueKey<IWeaponEntity, ICommand> ChangeWeaponCommand = new(nameof(ChangeWeaponCommand));
    }

}