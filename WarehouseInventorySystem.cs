using System;
using System.Collections.Generic;

namespace DCITAssignment
{
    // Custom exception for out-of-stock errors
    public class OutOfStockException : Exception
    {
        public OutOfStockException(string message) : base(message) { }
    }

    // Warehouse inventory management
    public class WarehouseInventorySystem
    {
        private Dictionary<string, int> inventory = new Dictionary<string, int>();

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Warehouse Inventory System ===");
                Console.WriteLine("1. Add Item");
                Console.WriteLine("2. Remove Item");
                Console.WriteLine("3. View Inventory");
                Console.WriteLine("0. Return to Main Menu");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddItem();
                        break;
                    case "2":
                        RemoveItem();
                        break;
                    case "3":
                        ViewInventory();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press Enter to try again.");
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
                if (inventory.ContainsKey(name))
                    inventory[name] += qty;
                else
                    inventory[name] = qty;

                Console.WriteLine("Item added successfully!");
            }
            else
            {
                Console.WriteLine("Invalid quantity entered.");
            }

            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        private void RemoveItem()
        {
            Console.Write("Enter item name to remove: ");
            string name = Console.ReadLine();

            Console.Write("Enter quantity to remove: ");
            if (int.TryParse(Console.ReadLine(), out int qty) && qty > 0)
            {
                try
                {
                    if (!inventory.ContainsKey(name) || inventory[name] < qty)
                        throw new OutOfStockException($"Not enough '{name}' in stock.");

                    inventory[name] -= qty;

                    if (inventory[name] == 0)
                        inventory.Remove(name);

                    Console.WriteLine("Item removed successfully!");
                }
                catch (OutOfStockException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Invalid quantity entered.");
            }

            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        private void ViewInventory()
        {
            Console.WriteLine("\n=== Current Inventory ===");
            if (inventory.Count == 0)
            {
                Console.WriteLine("No items in inventory.");
            }
            else
            {
                foreach (var item in inventory)
                {
                    Console.WriteLine($"{item.Key}: {item.Value}");
                }
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}
