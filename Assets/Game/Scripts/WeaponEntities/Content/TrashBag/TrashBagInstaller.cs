using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    [CreateAssetMenu(menuName = "Weapons/Trash Bag", fileName = "TrashBag")]
    public sealed class TrashBagInstaller : WeaponInstaller
    {
        public const int Capacity = 8;
        public override WeaponType Slot => WeaponType.TrashBag;

        [SerializeField, Min(0.1f)] private float _range = 4f;
        [SerializeField] private LayerMask _trashMask;
        [SerializeField] private LayerMask _obstacles;
        [SerializeField] private GameEntity _fullBag;
        [SerializeField, Min(0f)] private float _impulse = 4f;

        public override void Install(WeaponEntity entity, IGameEntity owner, Transform firePoint)
        {
            base.Install(entity, owner, firePoint);
            entity.Add(new WeaponTypeComponent(Slot));

            // Current counts free places. Spent is the number of items inside.
            var space = entity.Add(new ResourceComponent(Capacity));
            var detector = entity.Add(new TrashDetectorComponent(firePoint, _range, _trashMask, _obstacles));
            var collect = entity.Add(new CollectComponent(space, detector));
            var drop = entity.Add(new DropBagComponent(space, owner.Get<TrashBagFactory>(), firePoint, _fullBag, _impulse));

            var weapon = entity.Get<WeaponComponent>();
            weapon.SetPrimary(collect);
            weapon.SetSecondary(drop);
        }
    }
}
