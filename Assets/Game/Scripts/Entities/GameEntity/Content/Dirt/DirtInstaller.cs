using Game;
using UnityEngine;

namespace Game
{
    public class DirtInstaller : GameEntityInstaller
    {
        public override void Install(IGameEntity entity)
        {
            entity.AddInteractibleTag();
        }
    }
}


