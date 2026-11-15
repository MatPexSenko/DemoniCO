using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class MopInstaller : WeaponInstaller
    {
        [SerializeField]
        private Texture2D _brushTexture;
        
        [SerializeField]
        private int _health;
        
        [SerializeField]
        private int _maxHealth;

        public override void Install(IWeaponEntity entity)
        {
            base.Install(entity);

            entity.AddMopTag();
            
            entity.AddresetCommand(new Command());
            
            entity.AddHealth(new Variable<int>(_maxHealth));
            entity.AddMaxHealth(new Const<int>(_maxHealth));
            
            entity.AddBrush(_brushTexture);

            entity.GetFireCommand().AddAction(() =>
                CleanUseCases.RayClean(Camera.main.transform.position, Camera.main.transform.forward, 5f, ~8, entity));
            entity.AddIsClean(new Variable<bool>(true));
        }
    }
}