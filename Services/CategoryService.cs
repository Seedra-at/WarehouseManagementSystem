using System;
using System.Collections.Generic;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Exceptions;
using System.Text.RegularExpressions;

namespace WarehouseManagementSystem.Services
{
    public class CategoryService
    {
        private List<Category> categories;
        private int nextId;

        public CategoryService()
        {
            categories = new List<Category>();
            nextId = 1;
        }

        public void LoadCategories(List<Category> loadedCategories)
        {
            categories = loadedCategories;
            if (categories.Count > 0)
            {
                nextId = categories[categories.Count - 1].Id + 1;
            }
        }

        public List<Category> GetAllCategories()
        {
            return categories;
        }

        public Category GetCategoryById(int id)
        {
            foreach (var category in categories)
            {
                if (category.Id == id)
                {
                    return category;
                }
            }
            return null;
        }

        public void AddCategory(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidInputException("Category name cannot be empty");
            }

            if (!Regex.IsMatch(name, @"^[\p{IsArabic}\p{IsBasicLatin}\s\d]+$"))
            {
                throw new InvalidInputException("Category name contains invalid characters");
            }

            Category newCategory = new Category(nextId, name, description);
            categories.Add(newCategory);
            nextId++;
        }

        public void UpdateCategory(int id, string name, string description)
        {
            Category category = GetCategoryById(id);
            if (category == null)
            {
                throw new InvalidInputException("Category not found");

            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidInputException("Category name cannot be empty");
            }

            category.Name = name;
            category.Description = description;
        }

        public void DeleteCategory(int id)
        {
            Category category = GetCategoryById(id);
            if (category == null)
            {
                throw new InvalidInputException("Category not found");
            }

            categories.Remove(category);
        }
    }
}