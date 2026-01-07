using System;
using System.Collections.Generic;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Interfaces;
using WarehouseManagementSystem.Exceptions;

namespace WarehouseManagementSystem.Services
{
    public class OrderService : IPurchase
    {
        private List<Order> orders;
        private List<OrderItem> currentCart;
        private int nextId;
        private ProductService productService;

        public OrderService(ProductService productService)
        {
            this.productService = productService;
            orders = new List<Order>();
            currentCart = new List<OrderItem>();
            nextId = 1;
        }

        public void LoadOrders(List<Order> loadedOrders)
        {
            if (loadedOrders != null && loadedOrders.Count > 0)
            {
                orders = loadedOrders;
                int maxId = 0;
                foreach (var order in orders)
                {
                    if (order.Id > maxId)
                        maxId = order.Id;
                }
                nextId = maxId + 1;
            }
        }

        public List<Order> GetAllOrders()
        {
            return orders;
        }

        public Order GetOrderById(int id)
        {
            foreach (var order in orders)
            {
                if (order.Id == id)
                {
                    return order;
                }
            }
            return null;
        }

        public void AddItem(Product product, int quantity)
        {
            if (quantity <= 0)
            {
                throw new InvalidInputException("Quantity must be greater than zero");
            }

            if (product.Quantity < quantity)
            {
                throw new InvalidInputException($"  Only available quantity: {product.Quantity}");
            }

            OrderItem item = new OrderItem(
                product.Id,
                product.Name,
                quantity,
                product.Price,
                product.Cost
            );

            currentCart.Add(item);
        }

        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (var item in currentCart)
            {
                total += item.GetTotal();
            }
            return total;
        }

        public Order CompleteOrder(string customerName, IPayment payment)
        {
            if (currentCart.Count == 0)
            {
                throw new InvalidInputException("Shopping cart is empty");
            }

            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new InvalidInputException("Customer name is required");
            }

            decimal total = CalculateTotal();

            if (!payment.ProcessPayment(total))
            {
                throw new InvalidInputException("Payment falied");
            }

            Order newOrder = new Order(nextId, customerName);
            newOrder.PaymentMethod = payment.GetPaymentMethod();

            foreach (var item in currentCart)
            {
                newOrder.Items.Add(item);
                productService.UpdateStock(item.ProductId, -item.Quantity);
            }

            orders.Add(newOrder);
            nextId++;

            currentCart.Clear();

            return newOrder;
        }

        public List<OrderItem> GetCurrentCart()
        {
            return currentCart;
        }

        public void ClearCart()
        {
            currentCart.Clear();
        }

        public void RemoveFromCart(int index)
        {
            if (index >= 0 && index < currentCart.Count)
            {
                currentCart.RemoveAt(index);
            }
        }

        public List<Order> GetOrdersByCustomer(string customerName)
        {
            List<Order> result = new List<Order>();
            string searchName = customerName.ToLower().Trim();

            foreach (var order in orders)
            {
                if (order.CustomerName.ToLower().Contains(searchName))
                {
                    result.Add(order);
                }
            }
            return result;
        }

        public List<Order> GetOrdersByMonth(int year, int month)
        {
            List<Order> result = new List<Order>();

            foreach (var order in orders)
            {
                if (order.OrderDate.Year == year && order.OrderDate.Month == month)
                {
                    result.Add(order);
                }
            }
            return result;
        }
    }

    public class CashPayment : IPayment
    {
        public string GetPaymentMethod()
        {
            return "Cash";
        }

        public bool ProcessPayment(decimal amount)
        {
            return true;
        }
    }

    public class CardPayment : IPayment
    {
        public string GetPaymentMethod()
        {
            return " Credit Card";
        }

        public bool ProcessPayment(decimal amount)
        {
            return true;
        }
    }
}