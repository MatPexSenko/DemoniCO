using System;
using Game.GameEntities;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] 
        private GameEntity _player;
        
        private PlayerInput _playerInput;
        private FireComponent _fire;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            
            _playerInput = new PlayerInput();
            
        }

        private void OnEnable()
        {
            _playerInput.CoreInput.Enable();

            _playerInput.CoreInput.Jump.performed += Jump;

            _playerInput.CoreInput.Run.performed += RunStart;
            _playerInput.CoreInput.Run.canceled += RunEnd;
            
            // _playerInput.CoreInput.Crouch.performed += Crouch;
            // _playerInput.CoreInput.Crouch.canceled += Crouch;

            _playerInput.CoreInput.Fire.performed += Fire;
            _playerInput.CoreInput.Fire.canceled += ReleaseFire;

            _playerInput.CoreInput.PickMop.performed += ChangeActiveWeaponMop;
            _playerInput.CoreInput.PickTrashBag.performed += ChangeActiveWeaponTrashBag;
            _playerInput.CoreInput.PickHands.performed += ChangeActiveWeaponHands;

            _playerInput.CoreInput.ResetWeapon.performed += SecondaryFire;
        }

        private void ChangeActiveWeaponHands(InputAction.CallbackContext obj)
        {
            _player?.Get<WeaponInventoryComponent>().TrySelectActiveSlot(WeaponType.Hands);
        }

        private void SecondaryFire(InputAction.CallbackContext obj)
        {
            _fire = _player?.Get<FireComponent>();
            _fire?.SecondaryFire();
        }

        private void ChangeActiveWeaponMop(InputAction.CallbackContext obj)
        {
            _player?.Get<WeaponInventoryComponent>().TrySelectActiveSlot(WeaponType.Mop);
        }
        
        private void ChangeActiveWeaponTrashBag(InputAction.CallbackContext obj)
        {
            _player?.Get<WeaponInventoryComponent>().TrySelectActiveSlot(WeaponType.TrashBag);
        }

        private void Fire(InputAction.CallbackContext obj)
        {
            _fire = _player?.Get<FireComponent>();
            _fire?.Fire();
        }

        private void ReleaseFire(InputAction.CallbackContext obj)
        {
            if (Application.isFocused) _fire?.ReleaseFire();
            else _fire?.CancelFire();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) _fire?.CancelFire();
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
            
            _playerInput.CoreInput.Fire.performed -= Fire;
            _playerInput.CoreInput.Fire.canceled -= ReleaseFire;
            _fire?.CancelFire();
            
            _playerInput.CoreInput.PickMop.performed -= ChangeActiveWeaponMop;
            _playerInput.CoreInput.PickTrashBag.performed -= ChangeActiveWeaponTrashBag;
            _playerInput.CoreInput.PickHands.performed -= ChangeActiveWeaponHands;
            
            _playerInput.CoreInput.ResetWeapon.performed -= SecondaryFire;
            _playerInput.asset.Disable();
        }

        private void OnDestroy()
        {
            _playerInput?.Dispose();
        }

        private void Crouch()
        {
            
        }

        private void Jump(InputAction.CallbackContext obj)
        {
            _player?.Get<CharacterMotor>().SetJumpRequest();
        }

        private void Update()
        {
            if (_player == null)
                return;
            Transform camera = Camera.main.transform;
            if (camera != null)
                _player.Get<CharacterMotor>().Move(HandleKeyboard(camera));
            
        }

        private Vector3 HandleKeyboard(Transform camera)
        {
            Vector2 input = _playerInput.CoreInput.Move.ReadValue<Vector2>();
            
            var movementDirection = new Vector3(input.x, 0, input.y);
            
            Vector3 forward = camera.forward;
            Vector3 right = camera.right;
            
            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();
            
            Vector3 movement =
                right * movementDirection.x +
                forward * movementDirection.z;

            return movement;
        }
    }
}
