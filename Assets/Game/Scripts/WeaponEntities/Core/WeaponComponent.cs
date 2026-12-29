using System;

namespace Game.WeaponEntities
{
    public sealed class WeaponComponent
    {
        public interface IAction
        {
            bool CanExecute();
            void Execute();
        }

        public interface ITimedAction : IAction
        {
            Timer Delay { get; }
        }

        public interface IHoldAction : IAction
        {
            void Tick(float deltaTime);
            void Release();
            void Cancel();
        }

        private IAction _held;
        private Timer _pending;
        private float _repeatInterval;
        private Func<bool> _canRepeat;
        private float _elapsed;
        public bool IsHolding => _held != null;
        public bool IsPending => _pending?.IsRunning == true;
        public bool UsesHold => _primary is IHoldAction;
        public bool HasTimedSecondary => _secondary is ITimedAction;

        private IAction _primary;
        private IAction _secondary;

        public event Action OnSelected;
        public event Action OnDeselected;
        public event Action<IAction, bool> ActionStarted;

        public void SetPrimary(IAction action, float repeatInterval = 0f, Func<bool> canRepeat = null)
        {
            _primary = action;
            _repeatInterval = repeatInterval;
            _canRepeat = canRepeat;
        }

        public void SetSecondary(IAction action)
        {
            _secondary = action;
        }

        public bool PrimaryFire()
        {
            if (IsHolding || IsPending || _primary == null || !_primary.CanExecute())
                return false;

            if (UsesHold || _repeatInterval > 0f)
            {
                _held = _primary;
                _elapsed = 0f;
            }
            StartAction(_primary);
            return true;
        }

        private void StartAction(IAction action, bool repeated = false)
        {
            _pending = (action as ITimedAction)?.Delay;
            ActionStarted?.Invoke(action, repeated);
            action.Execute();
        }

        public bool Tick(float deltaTime)
        {
            _pending?.Tick(deltaTime);

            if (_held is IHoldAction hold)
            {
                hold.Tick(deltaTime);
                return false;
            }

            if (_held == null || _repeatInterval <= 0f) return false;
            _elapsed += deltaTime;
            // Frame deltas can add up to slightly less than the interval.
            if (IsPending || _elapsed + 0.000001f < _repeatInterval) return false;

            _elapsed = Math.Max(0f, _elapsed - _repeatInterval) % _repeatInterval;
            if (_canRepeat?.Invoke() == false || !_held.CanExecute()) return false;
            StartAction(_held, true);
            return true;
        }

        public void EndPrimary(bool cancel)
        {
            // Releasing stops repeats. Only cancellation interrupts a swing already started.
            if (cancel) _pending?.Cancel();
            var action = _held as IHoldAction;
            _held = null;
            if (cancel) action?.Cancel();
            else action?.Release();
        }

        public bool SecondaryFire()
        {
            if (IsHolding || IsPending || _secondary == null || !_secondary.CanExecute())
                return false;

            StartAction(_secondary);
            return true;
        }

        public void Select() => OnSelected?.Invoke();

        public void Deselect()
        {
            EndPrimary(true);
            OnDeselected?.Invoke();
        }
    }
}
