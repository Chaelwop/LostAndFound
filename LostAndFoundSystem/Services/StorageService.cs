using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using LostAndFoundSystem.Models;

namespace LostAndFoundSystem.Services
{
    public class StorageService
    {
        private readonly string _usersFilePath = "data/users.json";
        private readonly string _itemsFilePath = "data/items.json";

        public StorageService()
        {
            // Ensure data directory exists
            if (!Directory.Exists("data"))
            {
                Directory.CreateDirectory("data");
            }

            // Initialize files if they don't exist
            if (!File.Exists(_usersFilePath)) File.WriteAllText(_usersFilePath, "[]");
            if (!File.Exists(_itemsFilePath)) File.WriteAllText(_itemsFilePath, "[]");
        }

        public List<User> GetUsers()
        {
            var json = File.ReadAllText(_usersFilePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public void SaveUser(User user)
        {
            var users = GetUsers();
            user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);
            File.WriteAllText(_usersFilePath, JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true }));
        }

        public User? GetUserByUsername(string username)
        {
            return GetUsers().FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public List<LostItem> GetItems()
        {
            var json = File.ReadAllText(_itemsFilePath);
            return JsonSerializer.Deserialize<List<LostItem>>(json) ?? new List<LostItem>();
        }

        public void SaveItem(LostItem item)
        {
            var items = GetItems();
            item.Id = items.Count > 0 ? items.Max(i => i.Id) + 1 : 1;
            item.DateReported = DateTime.Now;
            items.Add(item);
            File.WriteAllText(_itemsFilePath, JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
        }

        public void DeleteItem(int id)
        {
            var items = GetItems();
            var itemToRemove = items.FirstOrDefault(i => i.Id == id);
            if (itemToRemove != null)
            {
                items.Remove(itemToRemove);
                File.WriteAllText(_itemsFilePath, JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
            }
        }
    }
}
