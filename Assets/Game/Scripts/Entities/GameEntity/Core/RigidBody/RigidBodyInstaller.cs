using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class RigidBodyInstaller : IGameEntityInstaller
    {
        [SerializeField]
        private Rigidbody rigidBody;
        
        public void Install(IGameEntity entity)
        {
            entity.AddRigidBody(rigidBody);
        }
    }
}