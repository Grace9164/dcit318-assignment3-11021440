using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n=== DCIT 318 Assignment 3 ===");
            Console.WriteLine("1. Question 1 - Student Grade Calculator");
            Console.WriteLine("2. Question 2 - Ticket Price Calculator");
            Console.WriteLine("3. Question 3 - Triangle Type Identifier");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");
            
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Question1.Run();
                    break;
                case "2":
                    Question2.Run();
                    break;
                case "3":
                    Question3.Run();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice, try again.");
                    break;
            }
        }
    }
}
