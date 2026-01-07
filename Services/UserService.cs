using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using WarehouseManagementSystem.Enums;
using WarehouseManagementSystem.Exceptions;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Services
{
    public class UserService
    {
        private List<User> users;
        private int nextId;
        private User currentUser;

        public UserService()
        {
            users = new List<User>();
            nextId = 1;
            currentUser = null;
        }

        public void LoadUsers(List<User> loadedUsers)
        {
            if (loadedUsers != null && loadedUsers.Count > 0)
            {
                users = loadedUsers;
                int maxId = 0;
                foreach (var user in users)
                {
                    if (user.Id > maxId)
                        maxId = user.Id;
                }
                nextId = maxId + 1;
            }
            else
            {
                // Create default admin account
                User admin = new User(nextId, "admin", "admin123", "System Administrator", UserRole.Admin);
                users.Add(admin);
                nextId++;
            }
        }

        public List<User> GetAllUsers()
        {
            return users;
        }

        public User GetCurrentUser()
        {
            return currentUser;
        }

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidInputException("Username and password are required");
            }

            foreach (var user in users)
            {
                if (user.Username == username && user.Password == password)
                {
                    currentUser = user;
                    return true;
                }
            }

            throw new InvalidInputException("Username or password is incorrect");
        }

        public void Logout()
        {
            currentUser = null;
        }

        public bool IsAdmin()
        {
            return currentUser != null && currentUser.Role == UserRole.Admin;
        }

        public void AddUser(string username, string password, string fullName, UserRole role)
        {
            // ═══════════════════════════════════════
            // SECURITY CHECK: Admin only
            // ═══════════════════════════════════════
            if (currentUser == null || currentUser.Role != UserRole.Admin)
            {
                throw new InvalidInputException("Access Denied! Only administrators can add users.");
            }

            // Validate input
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidInputException("Username and password are required");
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new InvalidInputException("Full name is required");
            }

            // Validate username format
            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_]{3,20}$"))
            {
                throw new InvalidInputException("Username must be 3-20 characters (letters, numbers, underscore only)");
            }

            // Check if username already exists
            foreach (var user in users)
            {
                if (user.Username.ToLower() == username.ToLower())
                {
                    throw new InvalidInputException($"Username '{username}' already exists");
                }
            }

            User newUser = new User(nextId, username, password, fullName, role);
            users.Add(newUser);
            nextId++;
        }
        public void UpdateUser(int id, string username, string password, string fullName, UserRole role)
        {
            if (currentUser == null || currentUser.Role != UserRole.Admin)
            {
                throw new InvalidInputException("Access Denied! Only administrators can update users.");
            }

            User user = GetUserById(id);
            if (user == null)
            {
                throw new InvalidInputException("User not found");
            }

            // Validate input
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new InvalidInputException("Username is required");
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new InvalidInputException("Full name is required");
            }

            foreach (var u in users)
            {
                if (u.Id != id && u.Username.ToLower() == username.ToLower())
                {
                    throw new InvalidInputException($"Username '{username}' already exists");
                }
            }

            
            user.Username = username;

            if (!string.IsNullOrWhiteSpace(password))
            {
                user.Password = password;
            }

            user.FullName = fullName;
            user.Role = role;
        }

        public void DeleteUser(int id)
        {
            if (currentUser == null || currentUser.Role != UserRole.Admin)
            {
                throw new InvalidInputException("Access Denied! Only administrators can delete users.");
            }

            User user = GetUserById(id);
            if (user == null)
            {
                throw new InvalidInputException("User not found");
            }

            if (user.Id == currentUser.Id)
            {
                throw new InvalidInputException("You cannot delete your own account");
            }

            if (user.Role == UserRole.Admin)
            {
                int adminCount = 0;
                foreach (var u in users)
                {
                    if (u.Role == UserRole.Admin)
                        adminCount++;
                }

                if (adminCount <= 1)
                {
                    throw new InvalidInputException("Cannot delete the last administrator account");
                }
            }

            users.Remove(user);
        }

        private User GetUserById(int id)
        {
            foreach (var user in users)
            {
                if (user.Id == id)
                {
                    return user;
                }
            }
            return null;
        }

        public bool UsernameExists(string username)
        {
            foreach (var user in users)
            {
                if (user.Username.ToLower() == username.ToLower())
                {
                    return true;
                }
            }
            return false;
        }
    }
}