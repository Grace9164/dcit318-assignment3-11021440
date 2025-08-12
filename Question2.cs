using System;

public static class Question2
{
    public static void Run()
    {
        Console.Write("Enter your age: ");
        if (int.TryParse(Console.ReadLine(), out int age))
        {
            double price;

            if (age <= 12)
                price = 5.00;
            else if (age <= 17)
                price = 7.00;
            else if (age <= 64)
                price = 10.00;
            else
                price = 6.00;

            Console.WriteLine($"Ticket Price: ${price:F2}");
        }
        else
        {
            Console.WriteLine("Invalid age entered.");
        }
    }
}
