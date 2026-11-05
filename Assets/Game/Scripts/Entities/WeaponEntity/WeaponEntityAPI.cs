using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [EntityExtensionsAPI]
    public static partial class WeaponEntityAPI
    {
        public static readonly ValueKey<IVariable<IGameEntity>> Owner = new(nameof(Owner));
        
        
        public static readonly ValueKey<IWeaponEntity, IExpression<bool>> FireCondition = new(nameof(FireCondition));
        public static readonly ValueKey<IWeaponEntity, ICompositeAction> FireAction = new(nameof(FireAction));
        public static readonly ValueKey<IWeaponEntity, IEvent> FireEvent = new(nameof(FireEvent));
    }

}