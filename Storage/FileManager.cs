using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Exceptions;

namespace WarehouseManagementSystem.Storage
{
    public class FileManager
    {
        private const string DATA_FOLDER = "Data";
        private const string CATEGORIES_FILE = "categories.dat";
        private const string PRODUCTS_FILE = "products.dat";
        private const string ORDERS_FILE = "orders.dat";
        private const string USERS_FILE = "users.dat";

        public FileManager()
        {
            if (!Directory.Exists(DATA_FOLDER))
            {
                Directory.CreateDirectory(DATA_FOLDER);
            }
        }

        private string GetFilePath(string fileName)
        {
            if (!Regex.IsMatch(fileName, @"^[\w\-. ]+\.dat$"))
            {
                throw new InvalidInputException("Invalid file name");
            }
            return Path.Combine(DATA_FOLDER, fileName);
        }

        public void SaveCategories(List<Category> categories)
        {
            try
            {
                string filePath = GetFilePath(CATEGORIES_FILE);
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, categories);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erorr saving categories   : " + ex.Message);
            }
        }

        public List<Category> LoadCategories()
        {
            try
            {
                string filePath = GetFilePath(CATEGORIES_FILE);
                if (!File.Exists(filePath))
                {
                    return new List<Category>();
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    return (List<Category>)formatter.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erorr reading categories   : " + ex.Message);
            }
        }

        public void SaveProducts(List<Product> products)
        {
            try
            {
                string filePath = GetFilePath(PRODUCTS_FILE);
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, products);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erorr saving products   : " + ex.Message);
            }
        }

        public List<Product> LoadProducts()
        {
            try
            {
                string filePath = GetFilePath(PRODUCTS_FILE);
                if (!File.Exists(filePath))
                {
                    return new List<Product>();
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    return (List<Product>)formatter.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erorr reading products: " + ex.Message);
            }
        }

        public void SaveOrders(List<Order> orders)
        {
            try
            {
                string filePath = GetFilePath(ORDERS_FILE);
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, orders);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erorr saving orders: " + ex.Message);
            }
        }

        public List<Order> LoadOrders()
        {
            try
            {
                string filePath = GetFilePath(ORDERS_FILE);
                if (!File.Exists(filePath))
                {
                    return new List<Order>();
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    return (List<Order>)formatter.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erorr reading orders: " + ex.Message);
            }
        }

        public void SaveUsers(List<User> users)
        {
            try
            {
                string filePath = GetFilePath(USERS_FILE);
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, users);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erorr saving users: " + ex.Message);
            }
        }

        public List<User> LoadUsers()
        {
            try
            {
                string filePath = GetFilePath(USERS_FILE);
                if (!File.Exists(filePath))
                {
                    return new List<User>();
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    return (List<User>)formatter.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erorr reading users: " + ex.Message);
            }
        }
        private const string RETURNS_FILE = "returns.dat";

        public void SaveReturns(List<Return> returns)
        {
            try
            {
                string filePath = GetFilePath(RETURNS_FILE);
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
#pragma warning disable SYSLIB0011
                    formatter.Serialize(fs, returns);
#pragma warning restore SYSLIB0011
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving returns: " + ex.Message);
            }
        }

        public List<Return> LoadReturns()
        {
            try
            {
                string filePath = GetFilePath(RETURNS_FILE);
                if (!File.Exists(filePath))
                {
                    return new List<Return>();
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
#pragma warning disable SYSLIB0011
                    return (List<Return>)formatter.Deserialize(fs);
#pragma warning restore SYSLIB0011
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading returns: " + ex.Message);
            }

        }
    }
}