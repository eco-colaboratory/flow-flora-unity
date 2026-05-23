using System;

namespace EcoGame.Inventory.Domain.Entities
{
    /// <summary>
    /// A decorative item placed in a garden. Mirrors backend `Decor` table.
    /// Stub for now — full decor placement system is out of scope for this phase.
    /// </summary>
    [Serializable]
    public class Decor
    {
        public string Id;
        public string Name;
        public int Price;
        public string ImageUrl;

        public Decor() { }

        public Decor(string id, string name, int price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
    }
}
