using System;

namespace WarehouseManagementSystem.Models
{
    [Serializable]
    public struct OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }

        public OrderItem(int productId, string productName, int quantity, decimal price, decimal cost)
        {
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            Price = price;
            Cost = cost;
        }

        public decimal GetTotal()
        {
            return Price * Quantity;
        }

        public decimal GetProfit()
        {
            return (Price - Cost) * Quantity;
        }
    }
}