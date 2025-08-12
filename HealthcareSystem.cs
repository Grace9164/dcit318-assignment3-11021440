using System;
using System.Collections.Generic;

namespace DCITAssignment
{
    // Generic Patient class
    public class Patient<T>
    {
        public T Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public Patient(T id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Age: {Age}";
        }
    }

    // Healthcare System using Generics and Collections
    public class HealthcareSystem
    {
        private List<Patient<int>> patients = new List<Patient<int>>();
        private int patientCounter = 1;

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Healthcare System ===");
                Console.WriteLine("1. Register Patient");
                Console.WriteLine("2. View All Patients");
                Console.WriteLine("0. Return to Main Menu");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RegisterPatient();
                        break;
                    case "2":
                        ViewPatients();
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

        private void RegisterPatient()
        {
            Console.Write("Enter patient name: ");
            string name = Console.ReadLine();

            Console.Write("Enter patient age: ");
            if (int.TryParse(Console.ReadLine(), out int age))
            {
                var patient = new Patient<int>(patientCounter++, name, age);
                patients.Add(patient);
                Console.WriteLine("Patient registered successfully!");
            }
            else
            {
                Console.WriteLine("Invalid age entered.");
            }

            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        private void ViewPatients()
        {
            Console.WriteLine("\n=== Registered Patients ===");
            if (patients.Count == 0)
            {
                Console.WriteLine("No patients found.");
            }
            else
            {
                foreach (var patient in patients)
                {
                    Console.WriteLine(patient);
                }
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}
