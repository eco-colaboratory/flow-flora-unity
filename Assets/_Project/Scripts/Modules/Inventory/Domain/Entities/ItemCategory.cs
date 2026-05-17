namespace EcoGame.Inventory.Domain.Entities
{
    /// <summary>
    /// Categorizes items to determine their behavior and usage logic.
    /// </summary>
    public enum ItemCategory
    {
        Seed,
        Consumable, // Fertilizer, Pesticide, etc.
        Decor,
        Tool,
        Currency
    }
}
