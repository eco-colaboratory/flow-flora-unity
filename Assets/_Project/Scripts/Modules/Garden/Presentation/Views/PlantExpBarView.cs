using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Presentation.Views
{
    /// <summary>
    /// World-space EXP bar attached as a child of a plant prefab. Driven by
    /// PlantView.UpdateVisuals — pure view component, no domain logic.
    /// </summary>
    public class PlantExpBarView : MonoBehaviour
    {
        [Header("Bar")]
        [Tooltip("Image with Image Type = Filled, Fill Method = Horizontal.")]
        [SerializeField] private Image _fillImage;

        [Header("Labels")]
        [SerializeField] private TMP_Text _levelLabel;
        [SerializeField] private TMP_Text _xpLabel;

        [Header("MAX State")]
        [Tooltip("GameObject shown when the plant has reached its final stage.")]
        [SerializeField] private GameObject _maxBadge;

        [Tooltip("Root that holds bar + xp label. Hidden when the plant is at max stage.")]
        [SerializeField] private GameObject _progressGroup;

        public void Refresh(PlantedFlower state, FlowerTemplate template)
        {
            if (state == null || template == null)
            {
                SetVisible(false);
                return;
            }

            SetVisible(true);

            int currentStage = template.ComputeStageForXp(state.CurrentXp);
            int maxStage = template.MaxStageLevel;
            int prevXp = template.GetXpRequiredForStage(currentStage);
            int nextXp = template.GetNextStageXp(currentStage);

            if (_levelLabel != null) _levelLabel.text = $"Lv.{currentStage}";

            bool atMax = currentStage >= maxStage || nextXp < 0;
            if (atMax)
            {
                if (_progressGroup != null) _progressGroup.SetActive(false);
                if (_maxBadge != null) _maxBadge.SetActive(true);
                if (_fillImage != null) _fillImage.fillAmount = 1f;
                if (_xpLabel != null) _xpLabel.text = "MAX";
                return;
            }

            if (_progressGroup != null) _progressGroup.SetActive(true);
            if (_maxBadge != null) _maxBadge.SetActive(false);

            int span = Mathf.Max(1, nextXp - prevXp);
            int into = Mathf.Clamp(state.CurrentXp - prevXp, 0, span);
            float t = (float)into / span;

            if (_fillImage != null) _fillImage.fillAmount = t;
            if (_xpLabel != null) _xpLabel.text = $"{state.CurrentXp} / {nextXp}";
        }

        private void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible) gameObject.SetActive(visible);
        }
    }
}
