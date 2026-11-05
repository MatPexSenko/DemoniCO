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
            
            _playerInput.CoreInput.Crouch.performed += Crouch;
            _playerInput.CoreInput.Crouch.canceled += Crouch;

            _playerInput.CoreInput.Interact.performed += Interact;
            _playerInput.CoreInput.Drop.performed += DropItem;

            _playerInput.CoreInput.Fire.performed += Fire;

        }

        private void Fire(InputAction.CallbackContext obj)
        {
            _entity.FireWithWeapon();
        }

        private void DropItem(InputAction.CallbackContext obj)
        {
            _entity.Drop();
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

            _playerInput.CoreInput.Crouch.performed -= Crouch;
            _playerInput.CoreInput.Crouch.canceled -= Crouch;
            
            _playerInput.CoreInput.Interact.performed -= Interact;
            _playerInput.CoreInput.Drop.performed -= DropItem;
            
            _playerInput.CoreInput.Fire.performed -= Fire;
        }

        private void Crouch(InputAction.CallbackContext obj)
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