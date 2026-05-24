using UnityEngine;
using UnityEngine.UI;
using EcoGame.Garden.Application.Managers;

namespace EcoGame.Garden.Presentation.Views
{
    /// <summary>
    /// Attach to the Harvest button in the HUD toolbar.
    /// Clicking activates harvest mode so the player can tap max-stage plots to collect.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class HarvestToolButton : MonoBehaviour
    {
        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(ActivateHarvestMode);
        }

        public void ActivateHarvestMode()
        {
            if (InteractionManager.Instance != null)
                InteractionManager.Instance.SelectHarvestMode();
            else
                Debug.LogWarning("[HarvestToolButton] InteractionManager.Instance not found.");
        }
    }
}
