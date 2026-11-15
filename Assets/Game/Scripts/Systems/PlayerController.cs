using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private GameEntity _entity;
        
        [SerializeField]
        private Transform _camera;
        
        [SerializeField]
        private PlayerInput _playerInput;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            
            
            _playerInput = new PlayerInput();
            
            var map = _playerInput.asset.FindActionMap("CoreInput");
            
            if (map == null)
            {
                return;
            }
        
            _playerInput.asset.Disable();
            map.Enable();


            _playerInput.CoreInput.Jump.performed += Jump;

            _playerInput.CoreInput.Run.performed += RunStart;
            _playerInput.CoreInput.Run.canceled += RunEnd;
            
            // _playerInput.CoreInput.Crouch.performed += Crouch;
            // _playerInput.CoreInput.Crouch.canceled += Crouch;

            _playerInput.CoreInput.Interact.performed += Interact;

            _playerInput.CoreInput.Fire.performed += Fire;

            _playerInput.CoreInput.PickMop.performed += ChangeActiveWeaponMop;
            _playerInput.CoreInput.PickTrashBag.performed += ChangeActiveWeaponTrashBag;
            _playerInput.CoreInput.PickHands.performed += ChangeActiveWeaponHands;

            _playerInput.CoreInput.ResetWeapon.performed += ResetWeapon;
        }

        private void ChangeActiveWeaponHands(InputAction.CallbackContext obj)
        {
            var x = _entity.GetActiveSlot();
            x.Value.GetChangeWeaponCommand().Invoke();
            if (_entity.TryGetHandsSlot(out IVariable<IWeaponEntity> hands))
            {
                x.Value = hands.Value;
            }
        }

        private void ResetWeapon(InputAction.CallbackContext obj)
        {
            if (_entity.TryGetActiveSlot(out IReactiveVariable<IWeaponEntity> weapon) && weapon.Value!=null)
            {
                weapon.Value.GetresetCommand().Invoke();
            }
        }

        private void ChangeActiveWeaponMop(InputAction.CallbackContext obj)
        {
            var x = _entity.GetActiveSlot();
            x.Value.GetChangeWeaponCommand().Invoke();

            if (_entity.TryGetMopSlot(out IVariable<IWeaponEntity> mop))
            {
                x.Value = mop.Value;
            }
        }
        
        private void ChangeActiveWeaponTrashBag(InputAction.CallbackContext obj)
        {
            var x = _entity.GetActiveSlot();
            x.Value.GetChangeWeaponCommand().Invoke();
            if (_entity.TryGetTrashBagSlot(out IVariable<IWeaponEntity> bag))
            {
                x.Value = bag.Value;
            }
        }

        private void Fire(InputAction.CallbackContext obj)
        {
            _entity.FireWithWeapon();
        }

        private void Interact(InputAction.CallbackContext obj)
        {
            _entity.InteractWith(_entity.GetTargetInteractible().Value);
        }

        private void RunEnd(InputAction.CallbackContext obj)
        {
            _entity.GetMoveSpeed().Value /= 1.4f;
        }

        private void RunStart(InputAction.CallbackContext obj)
        {
            _entity.GetMoveSpeed().Value *= 1.4f;

        }
        private void OnDisable()
        {
            _playerInput.CoreInput.Jump.performed -= Jump;
            
            _playerInput.CoreInput.Run.performed -= RunStart;
            _playerInput.CoreInput.Run.canceled -= RunEnd;

            // _playerInput.CoreInput.Crouch.performed -= Crouch;
            // _playerInput.CoreInput.Crouch.canceled -= Crouch;
            
            _playerInput.CoreInput.Interact.performed -= Interact;
            
            _playerInput.CoreInput.Fire.performed -= Fire;
            
            _playerInput.CoreInput.PickMop.performed -= ChangeActiveWeaponMop;
            _playerInput.CoreInput.PickTrashBag.performed -= ChangeActiveWeaponTrashBag;
            _playerInput.CoreInput.PickHands.performed -= ChangeActiveWeaponHands;
            
            _playerInput.CoreInput.ResetWeapon.performed -= ResetWeapon;
        }

        private void Crouch()
        {
            _entity.GetCrouchRequest().Invoke();
        }

        private void Jump(InputAction.CallbackContext obj)
        {
            var jumpRequest = _entity.GetJumpRequest();
            jumpRequest.Invoke();
        }

        private void Update()
        {
            HandleKeyboard();

            if (_playerInput.CoreInput.Crouch.IsPressed())
            {
                Crouch();
            }
        }

        private void HandleKeyboard()
        {
            Vector2 input = _playerInput.CoreInput.Move.ReadValue<Vector2>();
            
            var movementDirection = new Vector3(input.x, 0, input.y);
            
            Vector3 forward = _camera.forward;
            Vector3 right = _camera.right;
            
            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();
            
            Vector3 movement =
                right * movementDirection.x +
                forward * movementDirection.z;

            IRequest<Vector3> moveRequest = _entity.GetMoveRequest();
            moveRequest.Invoke(movement);
        }
    }
}