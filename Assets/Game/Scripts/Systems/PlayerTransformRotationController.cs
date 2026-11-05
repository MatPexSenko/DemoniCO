using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class PlayerTransformRotationController : MonoBehaviour
    {
        [SerializeField]
        private GameEntity _playerModel;
        
        [SerializeField]
        private Transform _camera;
            
        private float _lookSensitivity = 0.5f;
        
        private float cameraRotation;
        private float playerRotation;
        
        [SerializeField]
        private PlayerInput _playerInput;
            
        
        private void Awake()
        {
            _playerInput = new PlayerInput();
            
            var map = _playerInput.asset.FindActionMap("CoreInput");
            
            if (map == null)
            {
                return;
            }
        
            _playerInput.asset.Disable();
            map.Enable();
        }

        public void Update()
        {
            RotatePlayer();
        }
        
        private void RotatePlayer()
        {
            Vector2 mouseInput = _playerInput.CoreInput.CameraRotate.ReadValue<Vector2>();

            float mouseX = mouseInput.x * _lookSensitivity;
            float mouseY = mouseInput.y * _lookSensitivity;
            
            cameraRotation += mouseY;
            cameraRotation = Mathf.Clamp(cameraRotation, -55f, 55f);
            
            _camera.localRotation = Quaternion.Euler(-cameraRotation, 0f, 0f);

            playerRotation += mouseX;
            Quaternion moveDirection = Quaternion.Euler(0f, playerRotation, 0f);
            
            
            _playerModel.SetValue("RotateDirection", moveDirection);
        }
    }
}