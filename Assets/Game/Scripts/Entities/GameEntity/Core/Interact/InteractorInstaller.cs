using System;
using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    [Serializable]
    public sealed class InteractorInstaller : IGameEntityInstaller
    {
        public void Install(IGameEntity entity)
        {
            entity.AddTargetInteractible(new Variable<IGameEntity>());
        }
    }
}