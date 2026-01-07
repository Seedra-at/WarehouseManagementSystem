using System;

namespace WarehouseManagementSystem.Models
{
    [Serializable]
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int Quantity { get; set; }

        public Product()
        {
        }

        public Product(int id, string name, int categoryId, decimal price, decimal cost, int quantity)
        {
            Id = id;
            Name = name;
            CategoryId = categoryId;
            Price = price;
            Cost = cost;
            Quantity = quantity;
        }

        public decimal GetProfit()
        {
            return Price - Cost;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} - Price: {Price} L.S - Quantity: {Quantity}";
        }
    }
}