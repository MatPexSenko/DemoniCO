using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    [CreateAssetMenu(
        menuName = "Weapons/Hands",
        fileName = "Hands")]
    public sealed class HandsInstaller : WeaponInstaller
    {
        public override WeaponType Slot => WeaponType.Hands;

        [SerializeField, Min(0)]
        private int _damage = 67;

        [SerializeField, Min(0)]
        private float _cooldown = 0.3f;

        [SerializeField, Min(0f), Tooltip("Секунды от начала замаха до попадания.")]
        private float _attackDelay = 0.15f;

        [SerializeField, Min(0)]
        private float _distance = 3f;

        [SerializeField, Min(0)]
        private float _hitImpulse = 3f;

        [SerializeField]
        private LayerMask _layerMask =
            Physics.DefaultRaycastLayers;

        public override void Install(
            WeaponEntity entity,
            IGameEntity owner,
            Transform firePoint)
        {
            base.Install(entity, owner, firePoint);
            
            entity.Add(new WeaponTypeComponent(WeaponType.Hands));

            var damage = entity.Add(
                new DamageComponent(_damage));

            var cooldown = entity.Add(
                new CooldownComponent(_cooldown));

            var attack = entity.Add(
                new MeleeAttackComponent(
                    firePoint,
                    damage,
                    cooldown,
                    _distance,
                    _layerMask,
                    _hitImpulse,
                    _attackDelay));

            var drag = owner.Get<DragComponent>();

            var weapon = entity.Get<WeaponComponent>();

            weapon.SetPrimary(attack);
            weapon.SetSecondary(drag);

            weapon.OnDeselected += drag.Drop;
        }
    }
}
