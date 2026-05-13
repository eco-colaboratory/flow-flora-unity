using UnityEngine;
using UnityEngine.InputSystem;

namespace EcoGame.Player
{
    /// <summary>
    /// Handles 2D character movement and animation parameter updates using Unity's New Input System and Rigidbody2D.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 5f;
        
        [Header("Animation Settings")]
        [SerializeField] private Animator _animator;

        private Rigidbody2D _rb;
        private Vector2 _moveInput;
        private Vector2 _lastDirection = new Vector2(0, -1); // Default facing direction: Down

        private void Awake()
        {
            // Component Caching
            _rb = GetComponent<Rigidbody2D>();
            if (_animator == null) _animator = GetComponent<Animator>();
            
            // Prevent the character from rotating due to physics collisions
            _rb.freezeRotation = true;
            
            // Default to 0 for top-down games; set to positive value in Inspector for platformers
            _rb.gravityScale = 0f; 
        }

        /// <summary>
        /// Method called by the PlayerInput component via 'Send Messages' or 'Broadcast Messages'.
        /// Expected Action name: "Move"
        /// </summary>
        /// <param name="value">Input value from the Move action.</param>
        public void OnMove(InputValue value)
        {
            _moveInput = value.Get<Vector2>();
        }

        private void FixedUpdate()
        {
            // Apply movement in FixedUpdate for consistent physics simulation
            ApplyMovement();
            UpdateAnimation();
        }

        private void ApplyMovement()
        {
            // Update velocity based on move input and speed
            _rb.linearVelocity = _moveInput * _moveSpeed;
        }

        /// <summary>
        /// Updates Animator parameters based on movement input and state.
        /// </summary>
        private void UpdateAnimation()
        {
            if (_animator == null) return;

            // If the character is moving, store the last movement direction for idle states
            if (_moveInput.magnitude > 0.1f)
            {
                _lastDirection = _moveInput;
            }

            // Pass values to the Animator Controller
            _animator.SetFloat("Horizontal", _moveInput.x);
            _animator.SetFloat("Vertical", _moveInput.y);
            _animator.SetFloat("LastHorizontal", _lastDirection.x);
            _animator.SetFloat("LastVertical", _lastDirection.y);
            _animator.SetFloat("Speed", _moveInput.magnitude);
        }
    }
}
