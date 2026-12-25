using Game.GameEntities;

namespace Game.WeaponEntities
{
    public sealed class GrabComponent : WeaponComponent.IAction
    {
        private readonly DragComponent _drag;

        public GrabComponent(DragComponent drag)
        {
            _drag = drag;
        }

        public bool CanExecute()
        {
            return _drag != null;
        }

        public void Execute()
        {
            _drag.Drag();
        }

        public void Drop()
        {
            _drag.Drop();
        }
    }
}