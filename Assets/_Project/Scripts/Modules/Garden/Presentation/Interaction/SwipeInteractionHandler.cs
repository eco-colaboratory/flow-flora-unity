using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Application.Managers;
using EcoGame.Garden.Presentation.Views;

namespace EcoGame.Garden.Presentation.Interaction
{
    /// <summary>
    /// Handles swipe-based interactions using the New Input System.
    /// Detects plots under the pointer and queues actions for batch synchronization.
    /// Follows SOLID by separating input detection from business logic.
    /// </summary>
    public class SwipeInteractionHandler : MonoBehaviour
    {
        [Header("Tools Setup")]
        [Tooltip("The type of action currently selected (e.g., WATER, SEED, FERTILIZER).")]
        public string currentActionType = "WATER";

        [Tooltip("Layer mask for the plots to optimize raycasting.")]
        public LayerMask plotLayer;

        [Header("References")]
        [SerializeField] private Camera _mainCamera;

        private bool _isSwiping;
        private readonly HashSet<PlotView> _affectedPlots = new HashSet<PlotView>();

        private void Awake()
        {
            if (_mainCamera == null) _mainCamera = Camera.main;
        }

        private void Update()
        {
            HandleInput();
            
            if (_isSwiping)
            {
                DetectPlotUnderPointer();
            }
        }

        private void HandleInput()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
            {
                StartSwipe();
            }
            else if (mouse.leftButton.wasReleasedThisFrame)
            {
                EndSwipe();
            }
        }

        private void StartSwipe()
        {
            _isSwiping = true;
            _affectedPlots.Clear();
            Debug.Log("[SwipeInteractionHandler] Swipe sequence started.");
        }

        private void EndSwipe()
        {
            if (!_isSwiping) return;

            _isSwiping = false;
            if (_affectedPlots.Count > 0)
            {
                SendBatchActions();
            }
            Debug.Log("[SwipeInteractionHandler] Swipe sequence ended.");
        }

        private void DetectPlotUnderPointer()
        {
            var pointerPosition = Mouse.current.position.ReadValue();
            Ray ray = _mainCamera.ScreenPointToRay(pointerPosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, plotLayer))
            {
                if (hit.collider.TryGetComponent<PlotView>(out var plotView))
                {
                    if (!_affectedPlots.Contains(plotView))
                    {
                        _affectedPlots.Add(plotView);
                        ExecuteLocalPrediction(plotView);
                    }
                }
            }
        }

        private void ExecuteLocalPrediction(PlotView plotView)
        {
            // Trigger visual feedback immediately for smooth UX (Local Prediction)
            Debug.Log($"[SwipeInteractionHandler] Predicating {currentActionType} on plot {plotView.PlotId}");
            plotView.PlayCareEffect(currentActionType);
        }

        private void SendBatchActions()
        {
            if (_affectedPlots.Count == 0) return;

            Debug.Log($"[SwipeInteractionHandler] Preparing batch sync for {_affectedPlots.Count} plots.");

            List<CareAction> actions = new List<CareAction>();
            foreach (var plotView in _affectedPlots)
            {
                actions.Add(new CareAction(plotView.PlotId, currentActionType));
            }

            if (GardenManager.Instance != null)
            {
                GardenManager.Instance.SyncActions(actions);
            }
            else
            {
                Debug.LogWarning("[SwipeInteractionHandler] GardenManager instance not found. Actions could not be synced.");
            }
        }
    }
}
