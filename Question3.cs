using System;

public static class Question3
{
    public static void Run()
    {
        Console.Write("Enter length of side A: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter length of side B: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter length of side C: ");
        double c = Convert.ToDouble(Console.ReadLine());

        if (a + b > c && a + c > b && b + c > a)
        {
            if (a == b && b == c)
                Console.WriteLine("Equilateral Triangle");
            else if (a == b || b == c || a == c)
                Console.WriteLine("Isosceles Triangle");
            else
                Console.WriteLine("Scalene Triangle");
        }
        else
        {
            Console.WriteLine("The given sides do not form a valid triangle.");
        }
    }
}
