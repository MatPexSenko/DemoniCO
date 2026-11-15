using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class TrashInstaller : GameEntityInstaller
    {
        [SerializeField]
        private TransformInstaller transformInstaller;
        
        [SerializeField]
        private RigidBodyInstaller rigidBodyInstaller;
        
        [SerializeField]
        private DraggableInstaller draggableInstaller;
        public override void Install(IGameEntity entity)
        {
            entity.AddCleanableTag();
            
            transformInstaller.Install(entity);
            rigidBodyInstaller.Install(entity);
            draggableInstaller.Install(entity);
            
            entity.AddCleanTrashCommand(new Command<IWeaponEntity>());

            entity.GetCleanTrashCommand()
                .AddCondition(weapon => weapon.HasTrashBagTag())
                .AddAction(_ => this.gameObject.SetActive(false));
        }
    }
}