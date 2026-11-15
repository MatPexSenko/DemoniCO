using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class HandsInstaller : WeaponInstaller
    {
        public override void Install(IWeaponEntity entity)
        {
            base.Install(entity);

            entity.AddHandsTag();

            entity.GetFireCommand().AddAction(() =>
            {
                HandsUseCases.RayAction(Camera.main.transform.position, Camera.main.transform.forward, 5f, ~8, entity.GetOwner().Value);
            });

            entity.GetChangeWeaponCommand().AddAction(() =>
            {
                HandsUseCases.Drop(entity.GetOwner().Value);
            });
        }
    }
}