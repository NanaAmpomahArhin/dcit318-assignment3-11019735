using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private readonly List<T> _log = new();
        private readonly string _filePath;

        public InventoryLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Add(T item)
        {
            _log.Add(item);
        }

        public List<T> GetAll()
        {
            return new List<T>(_log);
        }

        public void SaveToFile()
        {
            try
            {
                var json = JsonSerializer.Serialize(_log, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
                Console.WriteLine($"[Info] Data saved to {_filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Failed to save data: {ex.Message}");
            }
        }

        public void LoadFromFile()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    Console.WriteLine("[Warning] File does not exist. No data loaded.");
                    return;
                }

                var json = File.ReadAllText(_filePath);
                var items = JsonSerializer.Deserialize<List<T>>(json);

                _log.Clear();
                if (items != null)
                    _log.AddRange(items);

                Console.WriteLine($"[Info] Data loaded from {_filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Failed to load data: {ex.Message}");
            }
        }
    }
}
