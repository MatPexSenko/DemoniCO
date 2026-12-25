using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    [RequireComponent(typeof(WeaponInventoryComponent))]
    public class Character : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private CharacterMotor _motor;
        [SerializeField] private HealthComponent _healthComponent;
        [SerializeField] private DetectInteractibleRaycastComponent _detect;
        [SerializeField] private WeaponInventoryComponent _weaponInventoryComponent;

        [Header("Movement")]
        [SerializeField] private CharacterController _controller;
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(0f)] private float _jumpHeight = 1.5f;
        [SerializeField] private float _gravity = -9.81f;

        [Header("Camera")]
        [SerializeField] private Transform _camera;
        [SerializeField, Min(0f)] private float _lookSensitivity = 0.5f;
        [SerializeField] private float _minPitch = -65f;
        [SerializeField] private float _maxPitch = 60f;

        [Header("Health")]
        [SerializeField, Min(0)] private int _maxHealth = 10;

        [Header("Interaction")]
        [SerializeField, Min(0f)] private float _interactionDistance = 3f;
        [SerializeField] private LayerMask _interactionLayerMask = ~0;

        [Header("Hands")]
        [SerializeField, Min(0f)] private float _pickupDistance = 3f;
        [SerializeField, Min(0f)] private float _holdDistance = 1.25f;
        [SerializeField] private LayerMask _pickupLayerMask = ~0;

        [Header("Mop")]
        [SerializeField] private Texture2D _mopBrushTexture;
        [SerializeField, Min(0f)] private float _mopCleanDistance = 5f;
        [SerializeField, Min(1)] private int _mopBrushRadiusPixels = 32;
        [SerializeField, Min(0)] private int _mopMaxHealth = 100_000;

        [Header("Equipment")]
        [SerializeField] private WeaponTool[] _startingTools = Array.Empty<WeaponTool>();

        public CharacterController Controller => _controller;
        public float MoveSpeed => _moveSpeed;
        public float JumpHeight => _jumpHeight;
        public float Gravity => _gravity;
        public Transform CameraTransform => _camera != null ? _camera : Camera.main?.transform;
        public float LookSensitivity => _lookSensitivity;
        public float MinPitch => _minPitch;
        public float MaxPitch => _maxPitch;
        public int MaxHealth => _maxHealth;
        public float InteractionDistance => _interactionDistance;
        public LayerMask InteractionLayerMask => _interactionLayerMask;
        public float PickupDistance => _pickupDistance;
        public float HoldDistance => _holdDistance;
        public LayerMask PickupLayerMask => _pickupLayerMask;
        public Texture2D MopBrushTexture => _mopBrushTexture;
        public float MopCleanDistance => _mopCleanDistance;
        public int MopBrushRadiusPixels => _mopBrushRadiusPixels;
        public int MopMaxHealth => _mopMaxHealth;
        public IReadOnlyList<WeaponTool> StartingTools => _startingTools;

        private void Awake()
        {
            if (_weaponInventoryComponent == null)
                _weaponInventoryComponent = GetComponent<WeaponInventoryComponent>();

            //_motor.AddCondition(() => _healthComponent.IsAlive());
        }

        public void SetMoveRequest(Vector3 moveRequest)
        {
            _motor.Move(moveRequest);
        }

        public void Jump()
        {
            _motor.SetJumpRequest();
        }

        public bool TrySelectTool(WeaponType slot)
        {
            Debug.Log(slot);
            return _weaponInventoryComponent.TrySelectActiveSlot(slot);
        }

        public void Fire()
        {
            var tool = _weaponInventoryComponent.ActiveTool;
            // if (tool != null)
            //     //tool.Use();
        }

        public void Rotate(Quaternion moveDirection)
        {
            _motor.Rotate(moveDirection);
        }
    }
}