using UnityEngine;

namespace Game
{
    public sealed class PushRigidbodiesBehaviour : IGameEntityEnable, IGameEntityDisable
    {
        private readonly ControllerHitEvents _events;
        private readonly float _pushPower;
        private readonly float _maxMass;
        private readonly LayerMask _layerMask;

        public PushRigidbodiesBehaviour(
            ControllerHitEvents events,
            float pushPower,
            float maxMass,
            LayerMask layerMask
        )
        {
            _events = events;
            _pushPower = pushPower;
            _maxMass = maxMass;
            _layerMask = layerMask;
        }

        private void OnHit(ControllerColliderHit hit)
        {
            Rigidbody body = hit.collider.attachedRigidbody;

            // Нет физики, объект кинематический или слой не подходит
            if (body == null || body.isKinematic)
                return;

            if ((_layerMask.value & (1 << hit.gameObject.layer)) == 0)
                return;

            // Не толкаем то, на чём стоим (иначе предмет «уезжает» из-под ног)
            if (hit.moveDirection.y < -0.3f)
                return;

            // Слишком тяжёлые не сдвигаем
            if (body.mass > _maxMass)
                return;

            // Толкаем только по горизонтали, в сторону движения
            Vector3 direction = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);

            // Лёгкие предметы летят быстрее, тяжёлые медленнее
            float massFactor = Mathf.Clamp01(1f / body.mass);

            body.linearVelocity = direction * (_pushPower * Mathf.Max(massFactor, 0.2f));
        }
        
        public void Enable(IGameEntity entity) => _events.OnHit += OnHit;
        public void Disable(IGameEntity entity) => _events.OnHit -= OnHit;
    }
}