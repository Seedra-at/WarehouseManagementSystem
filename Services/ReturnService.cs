using System;
using System.Collections.Generic;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Exceptions;

namespace WarehouseManagementSystem.Services
{
    public class ReturnService
    {
        private List<Return> returns;
        private int nextId;
        private OrderService orderService;
        private ProductService productService;

        public ReturnService(OrderService orderService, ProductService productService)
        {
            this.orderService = orderService;
            this.productService = productService;
            returns = new List<Return>();
            nextId = 1;
        }

        public void LoadReturns(List<Return> loadedReturns)
        {
            if (loadedReturns != null && loadedReturns.Count > 0)
            {
                returns = loadedReturns;
                int maxId = 0;
                foreach (var ret in returns)
                {
                    if (ret.Id > maxId)
                        maxId = ret.Id;
                }
                nextId = maxId + 1;
            }
        }

        public List<Return> GetAllReturns()
        {
            return returns;
        }

        public Return GetReturnById(int id)
        {
            foreach (var ret in returns)
            {
                if (ret.Id == id)
                {
                    return ret;
                }
            }
            return null;
        }

        public Return CreateReturn(int orderId, string reason, string processedBy, List<ReturnItem> items)
        {
            
            Order order = orderService.GetOrderById(orderId);
            if (order == null)
            {
                throw new InvalidInputException("Order not found  ");
            }

            
            foreach (var returnItem in items)
            {
                bool found = false;
                foreach (var orderItem in order.Items)
                {
                    if (orderItem.ProductId == returnItem.ProductId)
                    {
                        if (returnItem.Quantity > orderItem.Quantity)
                        {
                            throw new InvalidInputException($"Return quantity greater than quantity purchase {returnItem.ProductName}");
                        }
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    throw new InvalidInputException($"Product {returnItem.ProductName}Not found in the orginal order ");
                }
            }

            Return newReturn = new Return(nextId, orderId, order.CustomerName, reason, processedBy);

            foreach (var item in items)
            {
                newReturn.Items.Add(item);

                productService.UpdateStock(item.ProductId, item.Quantity);
            }

            newReturn.CalculateTotalRefund();
            returns.Add(newReturn);
            nextId++;

            return newReturn;
        }

        public List<Return> GetReturnsByCustomer(string customerName)
        {
            List<Return> result = new List<Return>();
            string searchName = customerName.ToLower().Trim();

            foreach (var ret in returns)
            {
                if (ret.CustomerName.ToLower().Contains(searchName))
                {
                    result.Add(ret);
                }
            }
            return result;
        }

        public List<Return> GetReturnsByMonth(int year, int month)
        {
            List<Return> result = new List<Return>();

            foreach (var ret in returns)
            {
                if (ret.ReturnDate.Year == year && ret.ReturnDate.Month == month)
                {
                    result.Add(ret);
                }
            }
            return result;
        }
        public decimal GetTotalRefundsForMonth(int year, int month)
        {
            decimal total = 0;
            List<Return> monthReturns = GetReturnsByMonth(year, month);

            foreach (var ret in monthReturns)
            {
                total += ret.TotalRefund;
            }

            return total;
        }
    }
}