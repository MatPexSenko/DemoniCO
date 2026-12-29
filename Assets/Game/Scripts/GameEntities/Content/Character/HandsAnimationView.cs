using Game.WeaponEntities;
using UnityEngine;

namespace Game.GameEntities
{
    [RequireComponent(typeof(Animator))]
    public sealed class HandsAnimationView : MonoBehaviour
    {
        [SerializeField] private Renderer _mop;
        [SerializeField] private Renderer _bag;

        private static readonly int Slot = Animator.StringToHash("WeaponType");
        private static readonly int Cleaning = Animator.StringToHash("IsCleaning");
        private static readonly int Attack = Animator.StringToHash("Attack");
        private static readonly int Grab = Animator.StringToHash("Grab");
        private static readonly int Wash = Animator.StringToHash("Wash");
        private static readonly int Dip = Animator.StringToHash("Dip");
        private static readonly int Collect = Animator.StringToHash("Collect");
        private static readonly int Throw = Animator.StringToHash("Throw");
        private static readonly int[] Triggers = { Attack, Grab, Wash, Dip, Collect, Throw };

        private Animator _animator;
        private WeaponInventoryComponent _inventory;
        private DragComponent _drag;
        private WeaponComponent _weapon;
        private CleanComponent _clean;
        private CollectComponent _collect;
        private bool _washing;

        public void Initialize(GameEntity character)
        {
            _animator = GetComponent<Animator>();
            _inventory = character.Get<WeaponInventoryComponent>();
            _drag = character.Get<DragComponent>();
            if (isActiveAndEnabled) Subscribe();
        }

        private void OnEnable()
        {
            if (_inventory != null) Subscribe();
        }

        private void Subscribe()
        {
            _inventory.ActiveToolChanged += Select;
            _drag.OnPickedUp += OnPickedUp;
            Select(_inventory.ActiveSlot);
        }

        private void OnDisable()
        {
            if (_inventory == null) return;
            _inventory.ActiveToolChanged -= Select;
            _drag.OnPickedUp -= OnPickedUp;
            UnbindTool();
        }

        private void UnbindTool()
        {
            if (_weapon != null) _weapon.ActionStarted -= OnAction;
            if (_clean != null) _clean.Washed -= OnWashed;
            if (_collect != null) _collect.Collected -= OnCollected;
            _weapon = null;
            _clean = null;
            _collect = null;
        }

        private void Select(WeaponType slot)
        {
            UnbindTool();
            var tool = _inventory.ActiveTool;
            if (tool != null)
            {
                _weapon = tool.Get<WeaponComponent>();
                _weapon.ActionStarted += OnAction;
                if (tool.TryGet(out _clean)) _clean.Washed += OnWashed;
                if (tool.TryGet(out _collect)) _collect.Collected += OnCollected;
            }

            _mop.enabled = slot == WeaponType.Mop;
            _bag.enabled = slot == WeaponType.TrashBag;
            StopCleaning();
            ResetTriggers();
            _animator.SetInteger(Slot, (int)slot);
            string idle = slot switch
            {
                WeaponType.Mop => "Base Layer.Mop.Idle",
                WeaponType.TrashBag => "Base Layer.TrashBag.Idle",
                _ => "Base Layer.Hands.Idle"
            };
            _animator.CrossFadeInFixedTime(idle, 0.09f, 0, 0f);
        }

        private void OnAction(WeaponComponent.IAction action, bool repeated)
        {
            switch (action)
            {
                case MeleeAttackComponent:
                    Trigger(Attack);
                    break;
                case DropBagComponent:
                    Trigger(Throw);
                    break;
                case CleanComponent when !repeated:
                    Trigger(Wash);
                    _washing = true;
                    break;
                case CleanComponent when _washing:
                    _animator.SetBool(Cleaning, true);
                    break;
            }
        }

        private void Update()
        {
            if (_washing && (_weapon == null || !_weapon.IsHolding)) StopCleaning();
        }

        private void StopCleaning()
        {
            _washing = false;
            _animator.SetBool(Cleaning, false);
        }

        private void OnPickedUp() => Trigger(Grab);
        private void OnWashed() => Trigger(Dip);
        private void OnCollected() => Trigger(Collect);

        private void ResetTriggers()
        {
            foreach (int id in Triggers) _animator.ResetTrigger(id);
        }

        private void Trigger(int id)
        {
            StopCleaning();
            ResetTriggers();
            _animator.SetTrigger(id);
        }
    }
}
