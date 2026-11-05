using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public sealed class DetectInteractibleRaycastInstaller : IGameEntityInstaller
    {
        [SerializeField] private Transform _origin;          // камера или точка перед персонажем
        [SerializeField] private float _distance = 3f;
        [SerializeField] private LayerMask _layerMask = ~0;
        [SerializeField] private Cooldown _period = 0.1f;    // неявное приведение из float

        [SerializeField] private ReactiveVariable<IGameEntity> _target;

        public void Install(IGameEntity entity)
        {
            entity.AddTargetInteractible(_target);

            entity.AddBehaviour(new DetectInteractibleRaycastBehaviour(
                _origin, _distance, _layerMask, _period
            ));
        }
    }
}