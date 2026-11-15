using UnityEngine;

namespace Game
{
    public class SwitchInstaller : GameEntityInstaller
    {
        [SerializeField]
        private InteractibleInstaller interactibleInstaller;
        
        public override void Install(IGameEntity entity)
        {
            interactibleInstaller.Install(entity);
            
            entity.GetInteractCommand().AddAction((_) => Debug.Log(_));
        }
    }
}