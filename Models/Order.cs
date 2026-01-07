using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseManagementSystem.Models
{
    [Serializable]
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> Items { get; set; }
        public string PaymentMethod { get; set; }

        public Order()
        {
            Items = new List<OrderItem>();
            OrderDate = DateTime.Now;
        }

        public Order(int id, string customerName)
        {
            Id = id;
            CustomerName = customerName;
            OrderDate = DateTime.Now;
            Items = new List<OrderItem>();
        }

        public decimal GetTotal()
        {
            decimal total = 0;
            foreach (var item in Items)
            {
                total += item.GetTotal();
            }
            return total;
        }

        public decimal GetTotalProfit()
        {
            decimal profit = 0;
            foreach (var item in Items)
            {
                profit += item.GetProfit();
            }
            return profit;
        }

        public string GenerateInvoice()
        {
            StringBuilder invoice = new StringBuilder();
            invoice.AppendLine("========================================");
            invoice.AppendLine("           Purchase Invoice ");
            invoice.AppendLine("========================================");
            invoice.AppendLine($"Invoice Number : {Id}");
            invoice.AppendLine($" CustomerName: {CustomerName}");
            invoice.AppendLine($"Date: {OrderDate:dd/MM/yyyy HH:mm}");
            invoice.AppendLine("----------------------------------------");
            invoice.AppendLine("Products:");

            foreach (var item in Items)
            {
                invoice.AppendLine($"  {item.ProductName}");
                invoice.AppendLine($"    Quantity: {item.Quantity} × {item.Price} = {item.GetTotal()} L.S");
            }

            invoice.AppendLine("----------------------------------------");
            invoice.AppendLine($" Total Amount: {GetTotal()}L.S");
            invoice.AppendLine($" PaymentMethod: {PaymentMethod}");
            invoice.AppendLine("========================================");
            invoice.AppendLine("        Thank You for your business  ");
            invoice.AppendLine("========================================");

            return invoice.ToString();
        }
    }
}