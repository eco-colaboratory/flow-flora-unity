namespace EcoGame.Inventory.Domain.Entities
{
    /// <summary>
    /// Categorizes items to determine their behavior and usage logic.
    /// </summary>
    public enum ItemCategory
    {
        Seed,          // Backed by FlowerTemplate
        Consumable,    // Backed by Item (Water, Fertilizer, Pesticide)
        Decor,         // Backed by Decor
        HarvestProduct // Backed by Item; yielded when harvesting a fully-grown flower
    }
}
