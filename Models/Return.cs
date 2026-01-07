using System;
using System.Collections.Generic;

namespace WarehouseManagementSystem.Models
{
    [Serializable]
    public class Return
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public DateTime ReturnDate { get; set; }
        public List<ReturnItem> Items { get; set; }
        public string Reason { get; set; }
        public decimal TotalRefund { get; set; }
        public string ProcessedBy { get; set; }

        public Return()
        {
            Items = new List<ReturnItem>();
            ReturnDate = DateTime.Now;
        }

        public Return(int id, int orderId, string customerName, string reason, string processedBy)
        {
            Id = id;
            OrderId = orderId;
            CustomerName = customerName;
            Reason = reason;
            ProcessedBy = processedBy;
            ReturnDate = DateTime.Now;
            Items = new List<ReturnItem>();
        }

        public decimal CalculateTotalRefund()
        {
            decimal total = 0;
            foreach (var item in Items)
            {
                total += item.GetRefundAmount();
            }
            TotalRefund = total;
            return total;
        }
    }

    [Serializable]
    public struct ReturnItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public ReturnItem(int productId, string productName, int quantity, decimal price)
        {
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            Price = price;
        }

        public decimal GetRefundAmount()
        {
            return Price * Quantity;
        }
    }
}