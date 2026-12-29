using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class DropBagComponent : WeaponComponent.ITimedAction
    {
        private readonly ResourceComponent _space;
        private readonly TrashBagFactory _factory;
        private readonly Transform _origin;
        private readonly GameEntity _prefab;
        private readonly float _impulse;
        public Timer Delay { get; }

        public DropBagComponent(ResourceComponent space, TrashBagFactory factory, Transform origin,
            GameEntity prefab, float impulse)
        {
            _space = space;
            _factory = factory;
            _origin = origin;
            _prefab = prefab;
            _impulse = impulse;
            // FPS_TrashBag_Throw opens the hand on frame 17 (24 fps, first frame 1).
            Delay = new Timer(16f / 24f, Release);
        }

        public bool CanExecute() => _space.IsEmpty && _origin && _prefab;

        public void Execute() => Delay.Start();

        private void Release()
        {
            if (CanExecute() && _factory.TrySpawn(_prefab, _origin, _impulse))
                _space.Refill();
        }
    }
}
