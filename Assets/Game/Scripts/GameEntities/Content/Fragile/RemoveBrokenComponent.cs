using System;
using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class RemoveBrokenComponent : IInitializable, IDisposable
    {
        private readonly FragileComponent _fragile;
        private readonly GameObject _owner;

        public RemoveBrokenComponent(FragileComponent fragile, GameObject owner)
        {
            _fragile = fragile;
            _owner = owner;
        }

        public void Initialize() => _fragile.OnBroken += Remove;

        private void Remove(Vector3 point, Vector3 normal)
        {
            // The original collider must no longer push the newly spawned pieces.
            _owner.SetActive(false);
            UnityEngine.Object.Destroy(_owner);
        }

        public void Dispose() => _fragile.OnBroken -= Remove;
    }
}
