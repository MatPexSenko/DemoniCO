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
        private CharacterMotor _motor;
        
        [SerializeField]
        private DetectInteractibleRaycastComponent _detect;
        
        [SerializeField]
        private Hands _hands;
        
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
           
        }

        private void ResetWeapon(InputAction.CallbackContext obj)
        {

        }

        private void ChangeActiveWeaponMop(InputAction.CallbackContext obj)
        {

        }
        
        private void ChangeActiveWeaponTrashBag(InputAction.CallbackContext obj)
        {

        }

        private void Fire(InputAction.CallbackContext obj)
        {
            _hands.Fire();
        }

        private void Interact(InputAction.CallbackContext obj)
        {
            _detect.Interact();
        }

        private void RunEnd(InputAction.CallbackContext obj)
        {
            
        }

        private void RunStart(InputAction.CallbackContext obj)
        {
            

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
            
        }

        private void Jump(InputAction.CallbackContext obj)
        {
            _motor.SetJumpRequest();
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

            _motor.SetMoveRequest(movement);
        }
    }
}