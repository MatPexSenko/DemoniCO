using System;
using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    [Serializable]
    public sealed class InteractibleInstaller : IGameEntityInstaller
    {
        public void Install(IGameEntity entity)
        {
            entity.AddInteractibleTag();
            entity.AddInteractCommand(new Command<IGameEntity>());
        }
    }
}