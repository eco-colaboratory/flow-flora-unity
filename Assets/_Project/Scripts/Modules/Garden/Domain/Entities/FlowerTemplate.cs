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
        public string HarvestProductId; // Item.Id yielded when this flower is harvested at max stage

        // Client-side balancing data (not in DB; loaded from ScriptableObject / metadata endpoint)
        public List<StageDefinition> Stages;

        public FlowerTemplate()
        {
            Stages = new List<StageDefinition>();
        }

        public int MaxStageLevel
        {
            get
            {
                if (Stages == null || Stages.Count == 0) return 1;
                int max = Stages[0].Level;
                for (int i = 1; i < Stages.Count; i++)
                    if (Stages[i].Level > max) max = Stages[i].Level;
                return max;
            }
        }

        /// <summary>
        /// XP threshold required to ENTER the given stage. Returns 0 if not found.
        /// </summary>
        public int GetXpRequiredForStage(int level)
        {
            if (Stages == null) return 0;
            for (int i = 0; i < Stages.Count; i++)
                if (Stages[i].Level == level) return Stages[i].XpRequired;
            return 0;
        }

        /// <summary>
        /// Determine the highest stage level whose XpRequired is &lt;= currentXp.
        /// Used by client visuals and mock server logic to recalc CurrentStage.
        /// </summary>
        public int ComputeStageForXp(int currentXp)
        {
            if (Stages == null || Stages.Count == 0) return 1;
            int best = Stages[0].Level;
            int bestXp = Stages[0].XpRequired;
            for (int i = 1; i < Stages.Count; i++)
            {
                var s = Stages[i];
                if (s.XpRequired <= currentXp && s.XpRequired >= bestXp)
                {
                    best = s.Level;
                    bestXp = s.XpRequired;
                }
            }
            return best;
        }

        /// <summary>
        /// XP needed to reach the NEXT stage from the current stage. Returns -1 if already at max.
        /// </summary>
        public int GetNextStageXp(int currentStage)
        {
            if (Stages == null || Stages.Count == 0) return -1;
            int nextLevel = int.MaxValue;
            int nextXp = -1;
            for (int i = 0; i < Stages.Count; i++)
            {
                var s = Stages[i];
                if (s.Level > currentStage && s.Level < nextLevel)
                {
                    nextLevel = s.Level;
                    nextXp = s.XpRequired;
                }
            }
            return nextXp;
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
