using System;

namespace DCITAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== DCIT 318 Assignment 2 Main Menu ===");
                Console.WriteLine("1. Finance Management System");
                Console.WriteLine("2. Healthcare System");
                Console.WriteLine("3. Warehouse Inventory System");
                Console.WriteLine("4. Student Grading System");
                Console.WriteLine("5. Inventory Logging System");
                Console.WriteLine("6. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var financeSystem = new FinanceManagementSystem();
                        financeSystem.Run();
                        break;
                    case "2":
                        var healthcareSystem = new HealthcareSystem();
                        healthcareSystem.Run();
                        break;
                    case "3":
                        var warehouseSystem = new WarehouseInventorySystem();
                        warehouseSystem.Run();
                        break;
                    case "4":
                        var gradingSystem = new StudentGradingSystem();
                        gradingSystem.Run();
                        break;
                    case "5":
                        var inventoryLogSystem = new InventoryLoggingSystem();
                        inventoryLogSystem.Run();
                        break;
                    case "6":
                        Console.WriteLine("Exiting program...");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press Enter to try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
