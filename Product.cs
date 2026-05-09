using System;

namespace InventorySystem
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        // Бонус
        public bool IsAvailable => Quantity > 0;

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name} | Price: {Price}$ | Quantity: {Quantity} | Available: {IsAvailable}";
        }
    }
}