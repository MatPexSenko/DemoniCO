using System.Numerics;
using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    public sealed class CrouchBehavior : IGameEntityFixedTick, IGameEntityInit
    {
        private IRequest _crouchRequest;
        private IFunction<bool> _crouchCondition;
        private IAction<bool> _crouchAction;
        
        private IVariable<Vector3> _velocity;

        public void Init(IGameEntity entity)
        {
            _crouchRequest = entity.GetCrouchRequest();
            _crouchCondition = entity.GetCrouchCondition();
            _crouchAction = entity.GetCrouchAction();
        }

        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            if (_crouchRequest.Consume())
            {
                _crouchAction.Invoke(true);
                return;
            }
            else
            {
                _crouchAction.Invoke(false);
            }
        }
    }
}