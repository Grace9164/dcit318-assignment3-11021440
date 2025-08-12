using System;
using System.Collections.Generic;
using System.IO;

namespace DCITAssignment
{
    public class StudentGradingSystem
    {
        public void Run()
        {
            Console.Clear();
            Console.WriteLine("=== Student Grading System ===");

            Console.Write("Enter the path to the student grades file: ");
            string filePath = Console.ReadLine();

            if (!File.Exists(filePath))
            {
                Console.WriteLine("File not found. Press Enter to return to the menu.");
                Console.ReadLine();
                return;
            }

            try
            {
                var grades = new Dictionary<string, double>();

                foreach (var line in File.ReadAllLines(filePath))
                {
                    var parts = line.Split(',');
                    if (parts.Length == 2 && double.TryParse(parts[1], out double grade))
                    {
                        grades[parts[0]] = grade;
                    }
                }

                Console.WriteLine("\n=== Student Grades ===");
                foreach (var entry in grades)
                {
                    Console.WriteLine($"{entry.Key}: {entry.Value} ({GetGradeLetter(entry.Value)})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }

        private string GetGradeLetter(double grade)
        {
            if (grade >= 80) return "A";
            if (grade >= 70) return "B";
            if (grade >= 60) return "C";
            if (grade >= 50) return "D";
            return "F";
        }
    }
}
