using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public sealed class DetectInteractibleRaycastBehaviour : IGameEntityInit, IGameEntityFixedTick, IGameEntityGizmos
    {
        private IVariable<IGameEntity> _target;

        private readonly Transform _origin;
        private readonly float _distance;
        private readonly LayerMask _layerMask;
        private readonly Cooldown _period;

        public DetectInteractibleRaycastBehaviour(
            Transform origin,
            float distance,
            LayerMask layerMask,
            Cooldown period
        )
        {
            _origin = Camera.main.transform;
            _distance = distance;
            _layerMask = layerMask;
            _period = period;
        }

        public void Init(IGameEntity entity)
        {
            _target = entity.GetTargetInteractible();
        }

        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            _period.Tick(deltaTime);
            if (!_period.IsCompleted())
                return;

            TargetUseCase.Raycast(
                _origin.position,
                _origin.forward,
                _distance,
                _layerMask,
                out IGameEntity target,
                InteractUseCases.IsInteractible
            );

            _target.Value = target;
            _period.ResetTime();
        }

        public void DrawGizmos(IGameEntity entity)
        {
            Gizmos.color = _target?.Value != null ? Color.green : Color.red;
            Gizmos.DrawRay(_origin.position, _origin.forward * _distance);
        }
    }
}