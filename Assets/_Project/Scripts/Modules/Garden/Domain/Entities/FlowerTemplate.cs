using System;
using System.Collections.Generic;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// Master data for a flower species. Mirrors backend `FlowerTemplate` table.
    /// Replaces the legacy `PlantDefinition`. Gameplay-related XP/cooldown values
    /// no longer live here — they belong on the `Item` (water/fertilizer/etc.) that
    /// performs the care action. Growth-stage thresholds remain client-side balancing data.
    /// </summary>
    [Serializable]
    public class FlowerTemplate
    {
        public string Id;
        public string Name;
        public int BasePrice;
        public string ImageUrl;
        public string SynergyId;

        // Client-side balancing data (not in DB; loaded from ScriptableObject / metadata endpoint)
        public List<StageDefinition> Stages;

        public FlowerTemplate()
        {
            Stages = new List<StageDefinition>();
        }
    }

    /// <summary>
    /// Definition for a specific growth stage of a flower.
    /// </summary>
    [Serializable]
    public class StageDefinition
    {
        public int Level;
        public int XpRequired;
        public string ModelKey;
    }
}
