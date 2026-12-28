using System;
using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class RemoveCleanedDirtComponent : IInitializable, IDisposable
    {
        private readonly DirtComponent _dirt;
        private readonly GameObject _root;

        public RemoveCleanedDirtComponent(DirtComponent dirt, GameObject root)
        {
            _dirt = dirt;
            _root = root;
        }

        public void Initialize()
        {
            _dirt.OnCleaned += Remove;
            if (_dirt.IsCleaned) Remove();
        }

        private void Remove()
        {
            _root.SetActive(false);
            UnityEngine.Object.Destroy(_root);
        }

        public void Dispose() => _dirt.OnCleaned -= Remove;
    }
}
