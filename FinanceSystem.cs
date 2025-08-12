using System;
using System.Collections.Generic;

namespace DCITAssignment
{
    // Record for financial transactions
    public record Transaction(string Description, decimal Amount, DateTime Date);

    // Interface for managing finances
    public interface IFinanceManager
    {
        void AddTransaction(string description, decimal amount);
        void ViewTransactions();
        decimal CalculateBalance();
    }

    // Sealed class for Finance System
    public sealed class FinanceSystem : IFinanceManager
    {
        private List<Transaction> transactions = new List<Transaction>();

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Finance Management System ===");
                Console.WriteLine("1. Add Transaction");
                Console.WriteLine("2. View Transactions");
                Console.WriteLine("3. View Balance");
                Console.WriteLine("0. Return to Main Menu");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTransactionMenu();
                        break;
                    case "2":
                        ViewTransactions();
                        break;
                    case "3":
                        Console.WriteLine($"Current Balance: {CalculateBalance():C}");
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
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

        private void AddTransactionMenu()
        {
            Console.Write("Enter description: ");
            string description = Console.ReadLine();

            Console.Write("Enter amount (use negative for expenses): ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                AddTransaction(description, amount);
                Console.WriteLine("Transaction added successfully!");
            }
            else
            {
                Console.WriteLine("Invalid amount entered.");
            }

            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        public void AddTransaction(string description, decimal amount)
        {
            transactions.Add(new Transaction(description, amount, DateTime.Now));
        }

        public void ViewTransactions()
        {
            Console.WriteLine("\n=== Transactions ===");
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions recorded.");
            }
            else
            {
                foreach (var t in transactions)
                {
                    Console.WriteLine($"{t.Date:g} - {t.Description}: {t.Amount:C}");
                }
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        public decimal CalculateBalance()
        {
            decimal balance = 0;
            foreach (var t in transactions)
            {
                balance += t.Amount;
            }
            return balance;
        }
    }
}
