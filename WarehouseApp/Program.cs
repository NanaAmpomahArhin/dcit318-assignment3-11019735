#nullable enable
using WarehouseApp.Services;
using WarehouseApp.Models;
using WarehouseApp.Exceptions;

namespace WarehouseApp
{
    public static class Program
    {
        public static void Main()
        {
            var manager = new WareHouseManager();
            manager.SeedData();

            Console.WriteLine("== Grocery Items ==");
            manager.PrintAllItems(manager.Groceries);

            Console.WriteLine("== Electronic Items ==");
            manager.PrintAllItems(manager.Electronics);

            // Test duplicate item
            try
            {
                manager.Electronics.AddItem(new ElectronicItem(1, "Tablet", 3, "Apple", 12));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
            }

            // Test removing non-existent item
            manager.RemoveItemById(manager.Groceries, 99);

            // Test invalid quantity
            try
            {
                manager.Electronics.UpdateQuantity(2, -5);
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
            }
        }
    }
}
