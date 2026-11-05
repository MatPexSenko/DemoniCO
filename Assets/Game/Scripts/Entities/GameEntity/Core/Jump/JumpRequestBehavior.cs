using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    public sealed class JumpRequestBehavior : IGameEntityInit, IGameEntityFixedTick
    {
        private IRequest _request;
        private IFunction<bool> _condition;
        private IAction<float> _action;
        public void Init(IGameEntity entity)
        {
            _request = entity.GetJumpRequest();
            _condition = entity.GetJumpCondition();
            _action = entity.GetJumpAction();
        }
        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            if (_request.Consume() && _condition.Invoke())
            {
                _action.Invoke(10f);
            }   
        }
    }
}