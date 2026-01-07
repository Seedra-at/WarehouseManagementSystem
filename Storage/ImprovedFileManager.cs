using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Exceptions;

namespace WarehouseManagementSystem.Storage
{
    public class ImprovedFileManager
    {
        private const string DATA_FOLDER = "Data";
        private const string BACKUP_FOLDER = "Data/Backups";
        private const string CATEGORIES_FILE = "categories.json";
        private const string PRODUCTS_FILE = "products.json";
        private const string ORDERS_FILE = "orders.json";
        private const string USERS_FILE = "users.json";

        public ImprovedFileManager()
        {
            if (!Directory.Exists(DATA_FOLDER))
            {
                Directory.CreateDirectory(DATA_FOLDER);
            }

            if (!Directory.Exists(BACKUP_FOLDER))
            {
                Directory.CreateDirectory(BACKUP_FOLDER);
            }
        }

        private string GetFilePath(string fileName)
        {
            if (!Regex.IsMatch(fileName, @"^[\w\-. ]+\.json$"))
            {
                throw new InvalidInputException("Invalid file name");
            }
            return Path.Combine(DATA_FOLDER, fileName);
        }

        private string GetBackupPath(string fileName)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string backupName = Path.GetFileNameWithoutExtension(fileName) + "_backup_" + timestamp + ".json";
            return Path.Combine(BACKUP_FOLDER, backupName);
        }

        private void SaveWithBackup<T>(List<T> data, string fileName)
        {
            string filePath = GetFilePath(fileName);

            if (File.Exists(filePath))
            {
                string backupPath = GetBackupPath(fileName);
                File.Copy(filePath, backupPath, true);

                CleanOldBackups(fileName, 5);
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string jsonData = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, jsonData, System.Text.Encoding.UTF8);
        }

        private void CleanOldBackups(string fileName, int keepCount)
        {
            string pattern = Path.GetFileNameWithoutExtension(fileName) + "_backup_*.json";
            string[] backupFiles = Directory.GetFiles(BACKUP_FOLDER, pattern);

            if (backupFiles.Length > keepCount)
            {
                Array.Sort(backupFiles);
                for (int i = 0; i < backupFiles.Length - keepCount; i++)
                {
                    File.Delete(backupFiles[i]);
                }
            }
        }

        private List<T> LoadData<T>(string fileName)
        {
            string filePath = GetFilePath(fileName);

            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            try
            {
                string jsonData = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                return JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? new List<T>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erorr reading file {fileName}: {ex.Message}");
            }
        }
        public void SaveCategories(List<Category> categories)
        {
            SaveWithBackup(categories, CATEGORIES_FILE);
        }

        public List<Category> LoadCategories()
        {
            return LoadData<Category>(CATEGORIES_FILE);
        }

        public void SaveProducts(List<Product> products)
        {
            SaveWithBackup(products, PRODUCTS_FILE);
        }

        public List<Product> LoadProducts()
        {
            return LoadData<Product>(PRODUCTS_FILE);
        }

        public void SaveOrders(List<Order> orders)
        {
            SaveWithBackup(orders, ORDERS_FILE);
        }

        public List<Order> LoadOrders()
        {
            return LoadData<Order>(ORDERS_FILE);
        }

        public void SaveUsers(List<User> users)
        {
            SaveWithBackup(users, USERS_FILE);
        }

        public List<User> LoadUsers()
        {
            return LoadData<User>(USERS_FILE);
        }

        public bool RestoreBackup(string fileName, DateTime backupDate)
        {
            string timestamp = backupDate.ToString("yyyyMMdd_HHmmss");
            string backupName = Path.GetFileNameWithoutExtension(fileName) + "_backup_" + timestamp + ".json";
            string backupPath = Path.Combine(BACKUP_FOLDER, backupName);

            if (!File.Exists(backupPath))
            {
                return false;
            }

            string filePath = GetFilePath(fileName);
            File.Copy(backupPath, filePath, true);
            return true;
        }

        public List<string> GetAvailableBackups(string fileName)
        {
            string pattern = Path.GetFileNameWithoutExtension(fileName) + "_backup_*.json";
            string[] backupFiles = Directory.GetFiles(BACKUP_FOLDER, pattern);

            List<string> backups = new List<string>();
            foreach (string file in backupFiles)
            {
                backups.Add(Path.GetFileName(file));
            }

            return backups;
        }
    }
}