using System;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// Represents a care action performed on a plant (e.g., watering, fertilizing).
    /// Used for syncing actions with the server.
    /// </summary>
    [Serializable]
    public class CareAction
    {
        public string ActionId;
        public string PlotId;
        public string ActionType; // e.g., "WATER", "FERTILIZE", "MEDICINE", "PLANT"
        public string ItemId; // Used for PLANT or FERTILIZE
        public DateTime Timestamp;

        public CareAction(string plotId, string actionType, string itemId = null)
        {
            ActionId = Guid.NewGuid().ToString();
            PlotId = plotId;
            ActionType = actionType;
            ItemId = itemId;
            Timestamp = DateTime.UtcNow;
        }
    }
}
