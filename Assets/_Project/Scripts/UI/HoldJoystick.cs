using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;
using System.Collections;

namespace EcoGame.Player
{
    /// <summary>
    /// Implements a dynamic joystick that activates after a long press.
    /// Complies with Senior Unity Developer guidelines:
    /// - No Update loop for timers (uses Coroutines).
    /// - Aggressive component caching.
    /// - Event-driven communication via Input System.
    /// </summary>
    public class HoldJoystick : OnScreenControl, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("UI References")]
        [SerializeField] private RectTransform _joystickBackground;
        [SerializeField] private RectTransform _joystickHandle;
        
        [Header("Settings")]
        [Tooltip("Duration in seconds to hold before the joystick appears.")]
        [SerializeField] private float _holdDuration = 0.5f;
        [Tooltip("Maximum radius for the joystick handle movement.")]
        [SerializeField] private float _movementRange = 50f;

        [InputControl(layout = "Vector2")]
        [SerializeField] private string _controlPath;

        private Coroutine _holdCoroutine;
        private bool _isJoystickActive = false;
        private Vector2 _pointerPosition;
        private Camera _uiCamera;
        private Canvas _parentCanvas;

        protected override string controlPathInternal
        {
            get => _controlPath;
            set => _controlPath = value;
        }

        private void Awake()
        {
            // Cache the parent Canvas during initialization to avoid repeated lookups during Drag events
            _parentCanvas = GetComponentInParent<Canvas>();
            
            // Set initial state: joystick should be hidden by default
            if (_joystickBackground != null)
            {
                _joystickBackground.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Triggered when the pointer starts touching the screen.
        /// Initiates the hold timer.
        /// </summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            _pointerPosition = eventData.position;
            
            // Determine the UI camera based on the Canvas render mode
            // ScreenSpaceOverlay requires a null camera for coordinate conversion utilities
            _uiCamera = (_parentCanvas != null && _parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay) 
                        ? null : eventData.pressEventCamera;

            // Start the hold countdown via Coroutine instead of Update loop
            if (_holdCoroutine != null) StopCoroutine(_holdCoroutine);
            _holdCoroutine = StartCoroutine(HoldCountdownRoutine());
        }

        /// <summary>
        /// Updates the pointer position and handle if the joystick is active.
        /// </summary>
        public void OnDrag(PointerEventData eventData)
        {
            _pointerPosition = eventData.position;

            if (_isJoystickActive)
            {
                UpdateHandlePosition();
            }
        }

        /// <summary>
        /// Deactivates the joystick and resets input values when the pointer is lifted.
        /// </summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            // Cancel the timer if the user releases before activation
            if (_holdCoroutine != null)
            {
                StopCoroutine(_holdCoroutine);
                _holdCoroutine = null;
            }
            
            _isJoystickActive = false;
            
            if (_joystickBackground != null)
            {
                _joystickBackground.gameObject.SetActive(false);
            }
            
            // Reset input values to zero
            SendValueToControl(Vector2.zero);
            
            if (_joystickHandle != null)
            {
                _joystickHandle.anchoredPosition = Vector2.zero;
            }
        }

        /// <summary>
        /// Coroutine that waits for the specified hold duration before activating the joystick.
        /// </summary>
        private IEnumerator HoldCountdownRoutine()
        {
            yield return new WaitForSeconds(_holdDuration);
            ActivateJoystick();
            _holdCoroutine = null;
        }

        /// <summary>
        /// Positions and activates the joystick UI.
        /// </summary>
        private void ActivateJoystick()
        {
            _isJoystickActive = true;
            _joystickBackground.gameObject.SetActive(true);

            // Convert screen point to world position relative to the background's parent
            // Assumes Joystick_Background Pivot is (0.5, 0.5) for perfect centering
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                _joystickBackground.parent as RectTransform,
                _pointerPosition,
                _uiCamera, 
                out Vector3 worldPos))
            {
                _joystickBackground.position = worldPos;
            }

            UpdateHandlePosition();
        }

        /// <summary>
        /// Calculates the handle's local position and sends the normalized vector to the Input System.
        /// </summary>
        private void UpdateHandlePosition()
        {
            // Convert screen point to local position within the background's RectTransform
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _joystickBackground,
                _pointerPosition,
                _uiCamera,
                out Vector2 localPos);

            // Clamp the handle movement within the defined range
            Vector2 clampedPos = Vector2.ClampMagnitude(localPos, _movementRange);
            _joystickHandle.anchoredPosition = clampedPos;

            // Send normalized vector to the Input System for the PlayerMovement to read
            SendValueToControl(clampedPos / _movementRange);
        }
    }
}
