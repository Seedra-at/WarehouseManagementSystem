using System;
using System.Collections.Generic;
using System.Text;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Services
{
    public class ReportService
    {
        private OrderService orderService;

        public ReportService(OrderService orderService)
        {
            this.orderService = orderService;
        }

        public string GenerateMonthlyReport(int year, int month)
        {
            StringBuilder report = new StringBuilder();
            List<Order> monthOrders = orderService.GetOrdersByMonth(year, month);

            report.AppendLine("════════════════════════════════════════════════════");
            report.AppendLine($"             Monthly Sales Report {month}/{year}");
            report.AppendLine("════════════════════════════════════════════════════");
            report.AppendLine("");

            if (monthOrders.Count == 0)
            {
                report.AppendLine("No sales in this month     ");
                report.AppendLine("════════════════════════════════════════════════════");
                return report.ToString();
            }

            decimal totalSales = 0;
            decimal totalProfit = 0;
            int totalOrders = monthOrders.Count;

            report.AppendLine($"Number of Orders : {totalOrders}");
            report.AppendLine("");
            report.AppendLine(" Order Details:");
            report.AppendLine("────────────────────────────────────────────────────");

            foreach (var order in monthOrders)
            {
                report.AppendLine($" Order Number: {order.Id} | Customer: {order.CustomerName}");
                report.AppendLine($"Date: {order.OrderDate:dd/MM/yyyy HH:mm}");
                report.AppendLine($"Amount: {order.GetTotal():F2} L.S | Profit: {order.GetTotalProfit():F2} L.S");
                report.AppendLine("");

                totalSales += order.GetTotal();
                totalProfit += order.GetTotalProfit();
            }

            report.AppendLine("════════════════════════════════════════════════════");
            report.AppendLine($" Total sales: {totalSales:F2} L.S");
            report.AppendLine($" Total Profit: {totalProfit:F2} L.S");
            report.AppendLine($"  Average Order Value: {(totalSales / totalOrders):F2} L.S");
            report.AppendLine("════════════════════════════════════════════════════");

            return report.ToString();
        }

        public string GenerateCustomerReport(string customerName)
        {
            StringBuilder report = new StringBuilder();
            List<Order> customerOrders = orderService.GetOrdersByCustomer(customerName);

            report.AppendLine("════════════════════════════════════════════════════");
            report.AppendLine($"          Customer Invoice: {customerName}");
            report.AppendLine("════════════════════════════════════════════════════");
            report.AppendLine("");

            if (customerOrders.Count == 0)
            {
                report.AppendLine("No invoices for this customer    ");
                report.AppendLine("════════════════════════════════════════════════════");
                return report.ToString();
            }

            decimal totalSpent = 0;

            foreach (var order in customerOrders)
            {
                report.AppendLine($" Invoice Number: {order.Id}");
                report.AppendLine($"Date: {order.OrderDate:dd/MM/yyyy HH:mm}");
                report.AppendLine($"PaymentMethod : {order.PaymentMethod}");
                report.AppendLine("Products:");

                foreach (var item in order.Items)
                {
                    report.AppendLine($"  • {item.ProductName} - Quantity: {item.Quantity} × {item.Price:F2} = {item.GetTotal():F2}L.S");
                }

                report.AppendLine($"Total: {order.GetTotal():F2} L.S");
                report.AppendLine("────────────────────────────────────────────────────");

                totalSpent += order.GetTotal();
            }
            report.AppendLine("════════════════════════════════════════════════════");
            report.AppendLine($"Number Invoice : {customerOrders.Count}");
            report.AppendLine($"Purchase Total : {totalSpent:F2} L.S");
            report.AppendLine("════════════════════════════════════════════════════");

            return report.ToString();
        }

        public string GenerateInventoryReport(List<Product> products, List<Category> categories)
        {
            StringBuilder report = new StringBuilder();

            report.AppendLine("════════════════════════════════════════════════════");
            report.AppendLine("               Inventory Report     ");
            report.AppendLine("════════════════════════════════════════════════════");
            report.AppendLine("");

            foreach (var category in categories)
            {
                report.AppendLine($"Category: {category.Name}");
                report.AppendLine("────────────────────────────────────────────────────");

                bool foundProducts = false;
                foreach (var product in products)
                {
                    if (product.CategoryId == category.Id)
                    {
                        foundProducts = true;
                        report.AppendLine($"  {product.Name}");
                        report.AppendLine($"    Quantity: {product.Quantity} | Price: {product.Price:F2} L.S");

                        if (product.Quantity < 10)
                        {
                            report.AppendLine("     warning:  Low stock!");
                        }
                    }
                }

                if (!foundProducts)
                {
                    report.AppendLine("No products in this category ");
                }

                report.AppendLine("");
            }

            report.AppendLine("════════════════════════════════════════════════════");

            return report.ToString();
        }
    }
}