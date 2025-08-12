using System;
using System.Collections.Generic;
using System.IO;

namespace DCITAssignment
{
    public record InventoryItem(string Name, int Quantity);

    public class InventoryLoggingSystem
    {
        private List<InventoryItem> items = new List<InventoryItem>();
        private string logFilePath = "inventory_log.txt";

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Inventory Logging System ===");
                Console.WriteLine("1. Add Item");
                Console.WriteLine("2. View Items");
                Console.WriteLine("3. Save and Exit to Main Menu");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddItem();
                        break;
                    case "2":
                        ViewItems();
                        break;
                    case "3":
                        SaveToFile();
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Press Enter to try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void AddItem()
        {
            Console.Write("Enter item name: ");
            string name = Console.ReadLine();

            Console.Write("Enter quantity: ");
            if (int.TryParse(Console.ReadLine(), out int qty) && qty > 0)
            {
                var newItem = new InventoryItem(name, qty);
                items.Add(newItem);
                Console.WriteLine("Item added successfully!");
            }
            else
            {
                Console.WriteLine("Invalid quantity.");
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        private void ViewItems()
        {
            Console.WriteLine("\n=== Current Inventory ===");
            if (items.Count == 0)
            {
                Console.WriteLine("No items available.");
            }
            else
            {
                foreach (var item in items)
                {
                    Console.WriteLine($"{item.Name} - {item.Quantity}");
                }
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        private void SaveToFile()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(logFilePath, true))
                {
                    foreach (var item in items)
                    {
                        sw.WriteLine($"{item.Name},{item.Quantity}");
                    }
                }
                Console.WriteLine("Data saved to log file successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
            }
        }
    }
}
