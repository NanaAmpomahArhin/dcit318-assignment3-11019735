using System;
using System.IO;

namespace InventorySystem
{
    public static class Program
    {
        public static void Main()
        {
            // Save file in project root
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "inventory.json");
            filePath = Path.GetFullPath(filePath);

            var app = new InventoryApp(filePath);

            // Seed sample data and save
            app.SeedSampleData();
            app.SaveData();

            // Simulate new session by creating new instance
            Console.WriteLine("\n[Simulating new session...]");
            var newApp = new InventoryApp(filePath);

            // Load and print
            newApp.LoadData();
            newApp.PrintAllItems();
        }
    }
}
