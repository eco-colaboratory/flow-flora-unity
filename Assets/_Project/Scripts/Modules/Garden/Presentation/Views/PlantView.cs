using UnityEngine;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Presentation.Views
{
    /// <summary>
    /// Visual representation of the plant itself.
    /// Handles model swapping and growth animations.
    /// </summary>
    public class PlantView : MonoBehaviour
    {
        [Header("State")]
        private PlantState _currentState;
        private GameObject _currentModel;

        /// <summary>
        /// Updates the plant visuals based on its current state.
        /// </summary>
        public void UpdateVisuals(PlantState state, GameObject stagePrefab)
        {
            if (state == null || stagePrefab == null) return;

            // Check if stage has changed or model is missing
            if (_currentModel == null || _currentState?.CurrentStage != state.CurrentStage)
            {
                SwapModel(stagePrefab);
            }

            _currentState = state;
        }

        private void SwapModel(GameObject prefab)
        {
            if (_currentModel != null)
            {
                Destroy(_currentModel);
            }

            _currentModel = Instantiate(prefab, transform);
            _currentModel.transform.localPosition = Vector3.zero;
            
            // Play a growth effect (e.g., scale up or particles)
            PlayGrowthEffect();
        }

        private void PlayGrowthEffect()
        {
            Debug.Log("[PlantView] Playing growth effect.");
            // Simple pop-up effect
            transform.localScale = Vector3.one * 0.8f;
            // TODO: Use DOTween or similar for smooth transitions
        }
    }
}
