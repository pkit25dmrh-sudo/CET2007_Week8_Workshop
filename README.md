# CET2007 Week 8 Workshop – Patient Triage System

This project completes the Week 8 Algorithms and Computational Efficiency workshop using a C# Console App (.NET Framework).

## Exercises included

- **Exercise 1 – Patient records:** `Patient` class with `Id`, `Name`, `Severity` and `IsRead` properties, a constructor, `ToString()`, a patient list and `foreach` display.
- **Exercise 2 – Linear Search and Bubble Sort:** case-insensitive search by patient name, manual Bubble Sort by ID in ascending order, and adding a new patient.
- **Exercise 3 – Binary Search and Insertion Sort:** manual Binary Search by ID after sorting by ID, and manual Insertion Sort by severity in descending order.
- **Exercise 4 – IComparable and built-in sorting:** `Patient` implements `IComparable<Patient>` and compares names alphabetically without case sensitivity. The menu uses `List<Patient>.Sort()` to sort by name.

## Files

- `Patient.cs` – Patient class and `IComparable<Patient>` implementation.
- `Program.cs` – sample patient records, searching, sorting, adding patients and menu.
- `CET2007_Week8_Workshop.csproj` – Visual Studio Console App project file targeting .NET Framework 4.8, with XML documentation generation enabled.

## Run the project

1. Open `CET2007_Week8_Workshop.csproj` in Visual Studio.
2. Build the project.
3. Run the program with **Ctrl + F5**.
4. Use menu options 1–7 to test the features. Choose 0 to exit.

## GitHub workshop tasks

Create the GitHub repository from Visual Studio as instructed in the workshop. Commit and push the completed work with a meaningful message. Update this README when you make changes. Suggested commit messages are `Exercise 1`, `Exercise 2`, `Exercise 3` and `Exercise 4`.
