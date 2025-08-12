using System;

public static class Question1
{
    public static void Run()
    {
        Console.Write("Enter student's score (0-100): ");
        if (double.TryParse(Console.ReadLine(), out double score))
        {
            if (score >= 80 && score <= 100)
                Console.WriteLine("Grade: A");
            else if (score >= 70)
                Console.WriteLine("Grade: B");
            else if (score >= 60)
                Console.WriteLine("Grade: C");
            else if (score >= 50)
                Console.WriteLine("Grade: D");
            else if (score >= 0)
                Console.WriteLine("Grade: F");
            else
                Console.WriteLine("Invalid score entered.");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a numeric score.");
        }
    }
}
