using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class TrashBagInstaller : WeaponInstaller
    {
        [SerializeField]
        private int _health;
        
        [SerializeField]
        private int _maxHealth;

        public override void Install(IWeaponEntity entity)
        {
            base.Install(entity);

            entity.AddTrashBagTag();

            entity.AddresetCommand(new Command());

            entity.AddHealth(new Variable<int>(_maxHealth));

            entity.GetresetCommand()
                .AddCondition(() => entity.GetHealth().Value <= 0)
                .AddAction(() => entity.GetHealth().Value = _maxHealth)
                .AddAction(() => MonoEntity.Create(entity.GetTrashPrefab(), entity.GetOwner().Value.GetPosition().Value,
                    entity.GetOwner().Value.GetRotation().Value));


            entity.GetFireCommand()
                .AddAction(() =>
                CleanUseCases.RayCleanTrash(Camera.main.transform.position, 
                    Camera.main.transform.forward,
                    5f,
                    ~8,
                    entity));
        }
    }
}