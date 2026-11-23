using UnityEngine;

namespace Game
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMotor : MonoBehaviour
    {
        [SerializeField] private CharacterController _controller;
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(0f)] private float _jumpHeight = 1.5f;
        [SerializeField] private float _gravity = -9.81f;

        private Vector3 _moveRequest;
        private Quaternion _rotationRequest = Quaternion.identity;
        private float _verticalVelocity;
        private bool _jumpRequested;

        private void Awake()
        {
            if (_controller == null)
                _controller = GetComponent<CharacterController>();
        }

        public void SetMoveRequest(Vector3 moveRequest)
        {
            _moveRequest = moveRequest;
        }

        public void SetRotateRequest(Quaternion rotateRequest)
        {
            _rotationRequest = rotateRequest;
        }

        public void SetJumpRequest()
        {
            _jumpRequested = true;
        }

        private void FixedUpdate()
        {
            bool isGrounded = _controller.isGrounded;

            if (isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;

            if (_jumpRequested && isGrounded)
            {
                _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            }

            _jumpRequested = false;
            _verticalVelocity += _gravity * Time.fixedDeltaTime;

            Vector3 horizontalMove = Vector3.ClampMagnitude(
                new Vector3(_moveRequest.x, 0f, _moveRequest.z),
                1f
            );

            Vector3 velocity = horizontalMove * _moveSpeed;
            velocity.y = _verticalVelocity;

            _controller.Move(velocity * Time.fixedDeltaTime);
            _moveRequest = Vector3.zero;

            if (_rotationRequest != Quaternion.identity)
            {
                _controller.transform.rotation = _rotationRequest;
                _rotationRequest = Quaternion.identity;
            }
        }
    }
}