using Game.GameEntities;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class DropBagComponent : WeaponComponent.IAction
    {
        private readonly ResourceComponent _space;
        private readonly TrashBagFactory _factory;
        private readonly Transform _origin;
        private readonly GameEntity _prefab;
        private readonly float _impulse;

        public DropBagComponent(ResourceComponent space, TrashBagFactory factory, Transform origin,
            GameEntity prefab, float impulse)
        {
            _space = space;
            _factory = factory;
            _origin = origin;
            _prefab = prefab;
            _impulse = impulse;
        }

        public bool CanExecute() => _space.IsEmpty && _origin && _prefab;

        public void Execute()
        {
            if (CanExecute() && _factory.TrySpawn(_prefab, _origin, _impulse))
                _space.Refill();
        }
    }
}
