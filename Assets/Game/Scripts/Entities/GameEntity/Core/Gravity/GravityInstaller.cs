using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public sealed class GravityInstaller : IGameEntityInstaller
    {
        public void Install(IGameEntity entity)
        {
            entity.AddVerticalSpeed(new Variable<float>());
            entity.AddBehaviour<GravityBehaviour>();
        }
    }
}