using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public sealed class GravityBehaviour : IGameEntityInit, IGameEntityFixedTick
    {
        private IVariable<float> _velocity;
        private CharacterController _characterController;

        public void Init(IGameEntity entity)
        {
            _velocity = entity.GetVerticalSpeed();
            _characterController = entity.GetCharacterController();
        }

        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            float verticalSpeed = _velocity.Value;

            float gravity = Constants.Gravity;

            if (verticalSpeed < 0f)
                gravity *= 2f;

            verticalSpeed -= gravity * deltaTime;
            _characterController.Move( new Vector3(0,verticalSpeed,0) * deltaTime);

            if (_characterController.isGrounded)
            {
                if (verticalSpeed < 0f)
                    verticalSpeed = -4f;
            }
            
            _velocity.Value = verticalSpeed;
        }
    }
}