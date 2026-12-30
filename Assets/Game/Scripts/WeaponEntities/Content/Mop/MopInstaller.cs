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

        [SerializeField, Min(0f), Tooltip("Секунды от начала замаха на ПКМ до попадания.")]
        private float _attackDelay = 0.25f;

        [SerializeField, Min(0)]
        private float _attackDistance = 3f;

        [SerializeField, Min(0)]
        private float _hitImpulse = 4f;

        [SerializeField]
        private LayerMask _attackLayerMask = Physics.DefaultRaycastLayers;

        [Header("Cleaning")]

        [SerializeField]
        private Texture2D _brushTexture;

        [SerializeField, Min(1)]
        private int _brushRadius = 32;

        [SerializeField, Min(0)]
        private float _cleanDistance = 5f;

        [SerializeField, Min(0.01f)]
        private float _cleanInterval = 0.3f;

        [SerializeField, Min(0f), Tooltip("Секунды от начала движения на ЛКМ до контакта с поверхностью или ведром.")]
        private float _cleanDelay = 0.15f;

        [SerializeField]
        private LayerMask _layerMask =
            Physics.DefaultRaycastLayers;

        [Header("Dirt spreading")]
        [SerializeField] private GameEntity _dirtPrefab;
        [SerializeField] private LayerMask _dirtySurfaceMask = 1 << 0 | 1 << 8;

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
                new ResourceComponent(_cleanliness));

            var damage = entity.Add(
                new DamageComponent(_damage));

            var cooldown = entity.Add(
                new CooldownComponent(_attackCooldown));

            var brush = entity.Add(
                new BrushComponent(
                    _brushTexture,
                    _brushRadius));

            var spreadDirt = entity.Add(
                new SpreadDirtComponent(
                    owner.Get<DirtFactory>(),
                    _dirtPrefab,
                    _dirtySurfaceMask));

            var clean = entity.Add(
                new CleanComponent(
                    firePoint,
                    brush,
                    owner.Get<MopCleaningJobs>(),
                    cleanliness,
                    health,
                    spreadDirt,
                    _cleanDistance,
                    _layerMask,
                    _cleanDelay));

            var attack = entity.Add(
                new MeleeAttackComponent(
                    firePoint,
                    damage,
                    cooldown,
                    _attackDistance,
                    _attackLayerMask,
                    _hitImpulse,
                    _attackDelay,
                    health));

            WeaponComponent weapon = entity.Get<WeaponComponent>();

            // Only a new press can leave a stain, even if cleaning used the last resource.
            weapon.SetPrimary(clean, _cleanInterval, clean.CanRepeat);
            weapon.SetSecondary(attack);
        }
    }
}
