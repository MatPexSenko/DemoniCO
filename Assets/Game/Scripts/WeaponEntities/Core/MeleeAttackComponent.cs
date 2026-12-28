using System;
using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class MeleeAttackComponent :
        WeaponComponent.ITimedAction
    {
        private readonly Transform _origin;

        private readonly DamageComponent _damage;
        private readonly CooldownComponent _cooldown;
        private readonly HealthComponent _durability;

        private readonly float _distance;
        private readonly int _layerMask;
        private readonly float _hitImpulse;

        public Timer Delay { get; }
        public event Action<IGameEntity> OnHit;

        public MeleeAttackComponent(
            Transform origin,
            DamageComponent damage,
            CooldownComponent cooldown,
            float distance,
            int layerMask,
            float hitImpulse,
            float attackDelay,
            HealthComponent durability = null)
        {
            _origin = origin;
            _damage = damage;
            _cooldown = cooldown;
            _distance = distance;
            _layerMask = layerMask;
            _hitImpulse = hitImpulse;
            _durability = durability;
            Delay = new Timer(attackDelay, Hit);
        }

        public bool CanExecute()
        {
            if (_origin == null || Delay.IsRunning || !_cooldown.IsReady)
                return false;

            if (_durability != null && !_durability.IsAlive)
                return false;

            return true;
        }

        public void Execute()
        {
            _cooldown.Start();
            Delay.Start();
        }

        private void Hit()
        {
            if (!_origin || (_durability != null && !_durability.IsAlive)) return;

            if (!Physics.Raycast(
                    _origin.position,
                    _origin.forward,
                    out RaycastHit hit,
                    _distance,
                    _layerMask,
                    QueryTriggerInteraction.Ignore))
                return;

            var body = hit.rigidbody;
            if (body && !body.isKinematic && _hitImpulse > 0f)
                body.AddForceAtPosition(_origin.forward * _hitImpulse, hit.point, ForceMode.Impulse);

            var target =
                hit.collider.GetComponentInParent<GameEntity>();

            if (target == null || !target.Initialized)
                return;

            if (!target.TryGet<TeamComponent>(out var team))
                return;

            if (team.Team != TeamType.ENEMIES)
                return;

            if (!target.TryGet<HealthComponent>(out var health))
                return;

            if (!health.IsAlive || _damage.Damage <= 0)
                return;

            health.TakeDamage(_damage.Damage);

            _durability?.TakeDamage(1);

            OnHit?.Invoke(target);
        }
    }
}
