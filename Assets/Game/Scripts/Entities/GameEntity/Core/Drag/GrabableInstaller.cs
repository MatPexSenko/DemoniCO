using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public sealed class GrabableInstaller : IGameEntityInstaller
    {
        public void Install(IGameEntity entity)
        {
            entity.AddDragPosition(new Variable<Transform>());
        }
    }
}