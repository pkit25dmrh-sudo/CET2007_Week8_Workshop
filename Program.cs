using System;
using System.Collections.Generic;

namespace CET2007_Week8_Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            List<Patient> patients = new List<Patient>
            {
                new Patient(101, "Alice Johnson", 4),
                new Patient(205, "Mark Adams", 2),
                new Patient(302, "Sara Lee", 5),
                new Patient(302, "vivan xetteri", 3),
                new Patient(302, "zain khan", 1)
            };

            Console.WriteLine("=== Patient Triage System ===");
            Console.WriteLine("Initial Patient List:");
            DisplayPatients(patients);

            bool running = true;

            while (running)
            {
                DisplayMenu();
                int choice = ReadInt("Choose: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Patient List:");
                        DisplayPatients(patients);
                        break;

                    case 2:
                        SearchPatientByName(patients);
                        break;

                    case 3:
                        Console.WriteLine("Sorting patients by ID (Bubble Sort)...");
                        BubbleSortById(patients);
                        DisplayPatients(patients);
                        break;

                    case 4:
                        SearchPatientById(patients);
                        break;

                    case 5:
                        Console.WriteLine("Sorting patients by Severity (Insertion Sort, high to low)...");
                        InsertionSortBySeverity(patients);
                        DisplayPatients(patients);
                        break;

                    case 6:
                        Console.WriteLine("Sorting patients by Name (built-in Sort using IComparable)...");
                        patients.Sort();
                        DisplayPatients(patients);
                        break;

                    case 7:
                        AddNewPatient(patients);
                        break;

                    case 0:
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please choose a number from 0 to 7.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine();
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("=== Patient Triage System - Exercise 4 ===");
            Console.WriteLine("1) Show all patients");
            Console.WriteLine("2) Search patient by Name (Linear Search)");
            Console.WriteLine("3) Sort by ID (Bubble Sort)");
            Console.WriteLine("4) Search patient by ID (Binary Search)");
            Console.WriteLine("5) Sort by Severity (Insertion Sort)");
            Console.WriteLine("6) Sort by Name (Built-in Sort using IComparable)");
            Console.WriteLine("7) Add new patient");
            Console.WriteLine("0) Exit");
        }

        private static void DisplayPatients(List<Patient> patients)
        {
            if (patients.Count == 0)
            {
                Console.WriteLine("No patient records available.");
                return;
            }

            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }
        }

        private static void SearchPatientByName(List<Patient> patients)
        {
            Console.Write("Enter a patient name to search: ");
            string searchName = Console.ReadLine();
            bool found = false;

            // Linear Search checks each patient in the list, one at a time.
            foreach (Patient patient in patients)
            {
                if (string.Equals(patient.Name, searchName, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Patient found: " + patient);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Patient not found.");
            }
        }

        private static void BubbleSortById(List<Patient> patients)
        {
            int n = patients.Count;

            // Bubble Sort has O(n^2) time complexity.
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (patients[j].Id > patients[j + 1].Id)
                    {
                        Patient temporary = patients[j];
                        patients[j] = patients[j + 1];
                        patients[j + 1] = temporary;
                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    break;
                }
            }
        }

        private static void SearchPatientById(List<Patient> patients)
        {
            // Binary Search requires the list to be sorted by ID first.
            BubbleSortById(patients);

            int searchId = ReadInt("Enter a patient ID to search: ");
            int result = BinarySearchById(patients, searchId);

            if (result >= 0)
            {
                Console.WriteLine("Patient found: " + patients[result]);
            }
            else
            {
                Console.WriteLine("Patient not found.");
            }
        }

        private static int BinarySearchById(List<Patient> patients, int searchId)
        {
            // Binary Search has O(log n) time complexity when the data is sorted.
            int low = 0;
            int high = patients.Count - 1;

            while (low <= high)
            {
                int middle = low + (high - low) / 2;

                if (patients[middle].Id == searchId)
                {
                    return middle;
                }

                if (patients[middle].Id < searchId)
                {
                    low = middle + 1;
                }
                else
                {
                    high = middle - 1;
                }
            }

            return -1;
        }

        private static void InsertionSortBySeverity(List<Patient> patients)
        {
            for (int i = 1; i < patients.Count; i++)
            {
                Patient currentPatient = patients[i];
                int j = i - 1;

                // Move patients with lower severity one position to the right.
                // This places the highest severity level first (descending order).
                while (j >= 0 && patients[j].Severity < currentPatient.Severity)
                {
                    patients[j + 1] = patients[j];
                    j--;
                }

                patients[j + 1] = currentPatient;
            }
        }

        private static void AddNewPatient(List<Patient> patients)
        {
            Console.WriteLine("Enter new patient details:");
            int id = ReadInt("ID: ");

            Console.Write("Name: ");
            string name = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Name cannot be empty. Enter Name: ");
                name = Console.ReadLine();
            }

            int severity;
            do
            {
                severity = ReadInt("Severity (1-5): ");
                if (severity < 1 || severity > 5)
                {
                    Console.WriteLine("Severity must be between 1 and 5.");
                }
            }
            while (severity < 1 || severity > 5);

            patients.Add(new Patient(id, name.Trim(), severity));
            Console.WriteLine("Patient added.");
        }

        private static int ReadInt(string prompt)
        {
            int value;
            Console.Write(prompt);

            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Please enter a valid number: ");
            }

            return value;
        }
    }
}
