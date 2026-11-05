using System;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public sealed class CharacterControllerInstaller : IGameEntityInstaller
    {
        [SerializeField]
        private CharacterController _controller;

        public void Install(IGameEntity entity)
        {
            entity.AddCharacterController(_controller);
        }
    }
}