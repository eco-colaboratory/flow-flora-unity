using System;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// Action types accepted by the care batch endpoint.
    /// String constants (not an enum) so the API contract stays simple JSON.
    /// </summary>
    public static class CareActionType
    {
        public const string Plant = "PLANT";
        public const string Water = "WATER";
        public const string Fertilize = "FERTILIZE";
        public const string Pesticide = "PESTICIDE";
        public const string Harvest = "HARVEST";
    }

    /// <summary>
    /// One care action performed on a plot. Carries an idempotency key for retry-safe sync.
    /// `ReferenceId` is the inventory entry consumed/used:
    ///   - PLANT  → FlowerTemplate.Id (the seed)
    ///   - WATER/FERTILIZE/PESTICIDE → Item.Id (the consumable)
    /// </summary>
    [Serializable]
    public class CareAction
    {
        public string ActionId;
        public string PlotId;
        public string ActionType;
        public string ReferenceId;
        public DateTime Timestamp;

        public CareAction(string plotId, string actionType, string referenceId = null)
        {
            ActionId = Guid.NewGuid().ToString();
            PlotId = plotId;
            ActionType = actionType;
            ReferenceId = referenceId;
            Timestamp = DateTime.UtcNow;
        }
    }
}
