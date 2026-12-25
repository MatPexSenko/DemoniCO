using Game.GameEntities;
using UnityEngine;

namespace Game
{
    public class PlayerTransformRotationController : MonoBehaviour
    {
        [SerializeField] private GameEntity _player;
        [SerializeField] private Transform _cameraTransform;
        
        private float cameraRotation;
        private float playerRotation;
        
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
            if (_player == null)
                return;

            Transform camera = _cameraTransform;
            
            Vector2 mouseInput = _playerInput.CoreInput.CameraRotate.ReadValue<Vector2>();

            float mouseX = mouseInput.x * 0.5f;
            float mouseY = mouseInput.y * 0.5f;
            
            cameraRotation += mouseY;
            cameraRotation = Mathf.Clamp(cameraRotation, -70, 50);
            
            _cameraTransform.localRotation = Quaternion.Euler(-cameraRotation, 0f, 0f);

            playerRotation += mouseX;
            Quaternion moveDirection = Quaternion.Euler(0f, playerRotation, 0f);
            
            _player.Get<CharacterMotor>().Rotate(moveDirection);
        }
    }
}