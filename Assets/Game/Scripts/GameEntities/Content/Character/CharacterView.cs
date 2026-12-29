using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.GameEntities
{
    public sealed class CharacterView : MonoBehaviour
    {
        private static readonly int IsMoving = Animator.StringToHash(nameof(IsMoving));
        private static readonly int InputX = Animator.StringToHash(nameof(InputX));
        private static readonly int InputZ = Animator.StringToHash(nameof(InputZ));
        private static readonly int MouseX = Animator.StringToHash(nameof(MouseX));
        
        private static readonly int Fire = Animator.StringToHash(nameof(Fire));
        
        [Header("Hands")]
        private static readonly int Hands = Animator.StringToHash(nameof(Hands));
        private static readonly int Mop = Animator.StringToHash(nameof(Mop));
        
        private float slowMouseX;
        private float inputX;
        private float inputZ;

        [SerializeField] private float smoothSpeed = 10f;
        
        [SerializeField]
        private GameEntity _character;
    
        [SerializeField]
        private Animator _animatorL;
        
        [SerializeField]
        private Animator _animatorHands;

        [SerializeField]
        private Renderer _renderer;
    
        [SerializeField]
        private float _moveThreshold = 0.05f;
    
        private float _moveTime;
    
        private WeaponInventoryComponent _inventory;
        private FireComponent _fire;

        private void Start()
        {
            // Existing scenes with the original Arms controller still use Fire.
            if (_animatorHands.TryGetComponent<HandsAnimationView>(out var hands))
            {
                hands.Initialize(_character);
                return;
            }

            _inventory = _character.Get<WeaponInventoryComponent>();
            _fire = _character.Get<FireComponent>();
            Subscribe();
        }

        private void OnEnable()
        {
            if (_inventory != null) Subscribe();
        }

        private void Subscribe()
        {
            _inventory.ActiveToolChanged += OnWeaponChange;
            _fire.OnFire += OnFire;
            OnWeaponChange(_inventory.ActiveSlot);
        }

        private void OnWeaponChange(WeaponType obj)
        {
            _animatorHands.SetBool(Hands, obj != WeaponType.Mop);
            _animatorHands.SetBool(Mop, obj == WeaponType.Mop);
        }

        private void OnDisable()
        {
            if (_inventory == null) return;
            _inventory.ActiveToolChanged -= OnWeaponChange;
            _fire.OnFire -= OnFire;
        }
    
        private void LateUpdate()
        {
            // if (_moveTime > 0 && Time.time - _moveTime > _moveThreshold)
            // {
            //     _animator.SetBool(IsMoving, false);
            //     _moveTime = 0;
            // }
            
            float mouseX = UnityEngine.Input.GetAxis("Mouse X");
            float horizontal = UnityEngine.Input.GetAxisRaw("Horizontal");
            float vertical = UnityEngine.Input.GetAxisRaw("Vertical");

            slowMouseX = Mathf.Lerp(slowMouseX, mouseX, smoothSpeed * Time.deltaTime);
            inputX = Mathf.Lerp(inputX, horizontal, smoothSpeed * Time.deltaTime);
            inputZ = Mathf.Lerp(inputZ, vertical, smoothSpeed * Time.deltaTime);

            _animatorL.SetFloat("MouseX", slowMouseX);
            _animatorL.SetFloat("InputX", inputX);
            _animatorL.SetFloat("InputZ", inputZ);
        }
        
        // private void OnMoved(Vector3 _)
        // {
        //     _animator.SetBool(IsMoving, true);
        //     _moveTime = Time.time;
        // }
        private void OnFire()
        {
            _animatorHands.SetTrigger(Fire);
            Debug.Log("FireView");
        }
    }
}
