using System;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class PushInstaller : IGameEntityInstaller
    {
        [SerializeField] private ControllerHitEvents _hitEvents;
        [SerializeField] private float _pushPower = 3f;
        [SerializeField] private float _maxMass = 50f;
        [SerializeField] private LayerMask _pushLayers = ~0;

        public void Install(IGameEntity entity)
        {
            entity.AddBehaviour(new PushRigidbodiesBehaviour(
                _hitEvents, _pushPower, _maxMass, _pushLayers
            ));
        }
    }
}