using System.Collections.Generic;
using UnityEngine;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Infrastructure.Data
{
    /// <summary>
    /// ScriptableObject wrapper for `FlowerTemplate` — client-side balancing data
    /// (stage thresholds, model keys) plus the server-authoritative identity fields.
    /// Used by metadata loaders to hydrate the in-memory template catalog.
    /// </summary>
    [CreateAssetMenu(fileName = "NewFlowerTemplate", menuName = "EcoGame/Garden/Flower Template")]
    public class FlowerTemplateSO : ScriptableObject
    {
        [Header("Identity (must match backend FlowerTemplate.Id)")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private int _basePrice;
        [SerializeField] private string _synergyId;

        [Header("Growth Stages")]
        [Tooltip("Ordered by Level ASC. CurrentXp >= XpRequired advances the stage.")]
        [SerializeField] private List<StageDefinition> _stages = new List<StageDefinition>();

        public string Id => _id;
        public string DisplayName => _displayName;
        public int BasePrice => _basePrice;
        public string SynergyId => _synergyId;
        public IReadOnlyList<StageDefinition> Stages => _stages;

        /// <summary>
        /// Builds the Domain `FlowerTemplate` instance from the serialized fields.
        /// </summary>
        public FlowerTemplate ToDomain()
        {
            var tmpl = new FlowerTemplate
            {
                Id = _id,
                Name = _displayName,
                BasePrice = _basePrice,
                SynergyId = _synergyId
            };
            tmpl.Stages.AddRange(_stages);
            return tmpl;
        }
    }
}
