using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Input
{
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoad]
#endif
    public class RepeatedHoldInteraction : IInputInteraction
    {
        public float TimeInterval;
        public int MaxRepeatCount;
        public bool UseInitialPress;
        public float PressPoint;
        
        private float _nextEventTime = 0f;
        private int _counter;

        static RepeatedHoldInteraction()
        {
            InputSystem.RegisterInteraction<RepeatedHoldInteraction>();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize() { }
        
        private void SetTimeout( ref InputInteractionContext context, float interval )
        {
            _nextEventTime = Time.time + interval;
            context.SetTimeout(interval);
        }
        
        private void Cancel( ref InputInteractionContext context )
        {
            _nextEventTime = 0;
            _counter = 0;
            context.Canceled();
        }
        
        public void Process(ref InputInteractionContext context)
        {
            switch ( context.phase ) {
                case InputActionPhase.Waiting:
                case InputActionPhase.Canceled:
                    if ( context.ControlIsActuated( PressPoint ) ) {
                        context.Started();
                        if ( UseInitialPress ) {
                            context.PerformedAndStayStarted();
                            ++_counter;
                        }
                        SetTimeout( ref context, TimeInterval );
                        //context.SetTotalTimeoutCompletionTime(MaxRepeatCount * CountTimeInterval);
                    };
                    break;
                
                case InputActionPhase.Started:
                    //ControlIsActuated returns false negative here
                    if ( !context.action.IsPressed() ) {
                        Cancel( ref context );
                        break;
                    }
                    
                    if ( _counter >= MaxRepeatCount ) {
                        Cancel( ref context );
                    } else if ( Time.time >= _nextEventTime - 0.01f ) {
                        context.PerformedAndStayStarted();
                        ++_counter;
                        SetTimeout( ref context, TimeInterval);
                    };
                    break;
                
                case InputActionPhase.Performed:
                    Cancel( ref context );
                    break;
            }
        }
        
        public void Reset() { }
    }
}