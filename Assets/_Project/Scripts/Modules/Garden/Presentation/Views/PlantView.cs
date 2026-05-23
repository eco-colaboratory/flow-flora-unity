using UnityEngine;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Presentation.Views
{
    /// <summary>
    /// Visual representation of the plant itself. Handles model swapping per stage.
    /// </summary>
    public class PlantView : MonoBehaviour
    {
        private PlantedFlower _currentState;
        private GameObject _currentModel;

        public void UpdateVisuals(PlantedFlower state, GameObject stagePrefab)
        {
            if (state == null || stagePrefab == null) return;

            if (_currentModel == null || _currentState?.CurrentStage != state.CurrentStage)
            {
                SwapModel(stagePrefab);
            }

            _currentState = state;
        }

        private void SwapModel(GameObject prefab)
        {
            if (_currentModel != null) Destroy(_currentModel);
            _currentModel = Instantiate(prefab, transform);
            _currentModel.transform.localPosition = Vector3.zero;
            transform.localScale = Vector3.one * 0.8f;
        }
    }
}
