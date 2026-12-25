using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    [CreateAssetMenu(
        menuName = "Weapons/Mop",
        fileName = "Mop")]
    public sealed class MopInstaller : WeaponInstaller
    {
        public override WeaponType Slot => WeaponType.Mop;

        [Header("Durability")]

        [SerializeField, Min(1)]
        private int _health = 100;

        [SerializeField, Min(1)]
        private int _cleanliness = 100000;

        [Header("Melee Attack")]

        [SerializeField, Min(0)]
        private int _damage = 15;

        [SerializeField, Min(0)]
        private float _attackCooldown = 0.5f;

        [SerializeField, Min(0)]
        private float _attackDistance = 3f;

        [Header("Cleaning")]

        [SerializeField]
        private Texture2D _brushTexture;

        [SerializeField, Min(1)]
        private int _brushRadius = 32;

        [SerializeField, Min(0)]
        private float _cleanDistance = 5f;

        [SerializeField]
        private LayerMask _layerMask =
            Physics.DefaultRaycastLayers;

        public override void Install(
            WeaponEntity entity,
            IGameEntity owner,
            Transform firePoint)
        {
            base.Install(entity, owner, firePoint);

            entity.Add(new WeaponTypeComponent(WeaponType.Mop));

            var health = entity.Add(
                new HealthComponent(_health));

            var cleanliness = entity.Add(
                new CleanlinessComponent(_cleanliness));

            var damage = entity.Add(
                new DamageComponent(_damage));

            var cooldown = entity.Add(
                new CooldownComponent(_attackCooldown));

            var brush = entity.Add(
                new BrushComponent(
                    _brushTexture,
                    _brushRadius));

            var clean = entity.Add(
                new CleanComponent(
                    firePoint,
                    brush,
                    cleanliness,
                    health,
                    _cleanDistance,
                    _layerMask));

            var attack = entity.Add(
                new MeleeAttackComponent(
                    firePoint,
                    damage,
                    cooldown,
                    _attackDistance,
                    _layerMask,
                    health));

            WeaponComponent weapon = entity.Get<WeaponComponent>();

            weapon.SetPrimary(clean);
            weapon.SetSecondary(attack);
        }
    }
}
