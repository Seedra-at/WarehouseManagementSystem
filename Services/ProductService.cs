using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using WarehouseManagementSystem.Exceptions;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Services
{
    public class ProductService
    {
        private List<Product> products;
        private int nextId;

        public ProductService()
        {
            products = new List<Product>();
            nextId = 1;
        }

        public void LoadProducts(List<Product> loadedProducts)
        {
            products = loadedProducts;
            if (products.Count > 0)
            {
                nextId = products[products.Count - 1].Id + 1;
            }
        }

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public Product GetProductById(int id)
        {
            foreach (var product in products)
            {
                if (product.Id == id)
                {
                    return product;
                }
            }
            throw new ProductNotFoundException($"Product by {id} not found");
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (product.CategoryId == categoryId)
                {
                    result.Add(product);
                }
            }
            return result;
        }

        public void AddProduct(string name, int categoryId, decimal price, decimal cost, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidInputException("Product name cannot be empty");
            }

            if (price <= 0)
            {
                throw new InvalidInputException("Price must be greater than zero");
            }

            if (cost < 0)
            {
                throw new InvalidInputException("Cost cannot be negative");
            }

            if (quantity < 0)
            {
                throw new InvalidInputException("Quantity cannot be negative");
            }

            Product newProduct = new Product(nextId, name, categoryId, price, cost, quantity);
            products.Add(newProduct);
            nextId++;
        }

        public void UpdateProduct(int id, string name, int categoryId, decimal price, decimal cost, int quantity)
        {
            Product product = GetProductById(id);

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidInputException("Product name cannot be empty");
            }

            product.Name = name;
            product.CategoryId = categoryId;
            product.Price = price;
            product.Cost = cost;
            product.Quantity = quantity;
        }

        public void DeleteProduct(int id)
        {
            Product product = GetProductById(id);
            products.Remove(product);
        }

        public void UpdateStock(int productId, int quantity)
        {
            Product product = GetProductById(productId);
            if (product.Quantity + quantity < 0)
            {
                throw new InvalidInputException("Not enough quantity");
            }
            product.Quantity += quantity;
        }
    }
}