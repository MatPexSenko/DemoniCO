using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public sealed class MoveBehavior : IGameEntityFixedTick, IGameEntityInit
    {
        private IRequest<Vector3> _moveRequest;
        private IFunction<Vector3, bool> _moveCondition;
        private IAction<Vector3, float> _moveAction;
        private IEvent<Vector3> _moveEvent;
        
        private IVariable<Vector3> _velocity;
        
        public void Init(IGameEntity entity)
        {
            _moveRequest = entity.GetMoveRequest();
            _moveCondition = entity.GetMoveCondition();
            _moveAction = entity.GetMoveAction();
            _moveEvent = entity.GetMoveEvent();
        }
        
        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            if (_moveRequest.Consume(out Vector3 moveDirection) && moveDirection != Vector3.zero && _moveCondition.Invoke(moveDirection))
            {
                _moveAction.Invoke(moveDirection, deltaTime);
                _moveEvent.Invoke(moveDirection);
                
                return;
            }
            _moveEvent.Invoke(Vector3.zero);
        }
    }
    
}