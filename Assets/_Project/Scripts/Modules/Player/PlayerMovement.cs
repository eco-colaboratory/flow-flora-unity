using UnityEngine;
using UnityEngine.InputSystem;

namespace EcoGame.Player
{
    /// <summary>
    /// Handles 2D character movement using Unity's New Input System and Rigidbody2D.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 5f;
        
        private Rigidbody2D _rb;
        private Vector2 _moveInput;

        private void Awake()
        {
            // Component Caching
            _rb = GetComponent<Rigidbody2D>();
            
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
        }

        private void ApplyMovement()
        {
            // Update velocity based on move input and speed
            _rb.linearVelocity = _moveInput * _moveSpeed;
        }
    }
}
