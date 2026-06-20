using System;
using System.Collections.Generic;

class Program
{
    List<string> studentNames = new List<string>();
    List<double> studentGrade1 = new List<double>();
    List<double> studentGrade2 = new List<double>();
    List<double> studentGrade3 = new List<double>();

    static void Main()
    {
        Program program = new Program();
        program.Start();
    }

    private void Start()
    {
        string choice = "";

        while (choice != "5")
        {
            Console.WriteLine("\n===== STUDENT SYSTEM =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Compute Average Grade");
            Console.WriteLine("4. Find Highest Grade");
            Console.WriteLine("5. Exit");
            Console.WriteLine("=========================");
            Console.Write("Choose an option: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                AddStudent();
            }
            else if (choice == "2")
            {
                ViewStudents();
            }
            else if (choice == "3")
            {
                ComputeAverage();
            }
            else if (choice == "4")
            {
                FindHighestGrade();
            }
            else if (choice == "5")
            {
                Console.WriteLine("\nExiting program...");
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid option. Try again.");
            }
        }
    }

    private void AddStudent()
    {
        Console.WriteLine();
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        Console.Write("Enter grade 1: ");
        double g1 = double.Parse(Console.ReadLine());

        Console.Write("Enter grade 2: ");
        double g2 = double.Parse(Console.ReadLine());

        Console.Write("Enter grade 3: ");
        double g3 = double.Parse(Console.ReadLine());

        studentNames.Add(name);
        studentGrade1.Add(g1);
        studentGrade2.Add(g2);
        studentGrade3.Add(g3);

        Console.WriteLine("Student added successfully!");
    }

    private void ViewStudents()
    {
        if (studentNames.Count == 0)
        {
            Console.WriteLine("\nNo students found.");
            return;
        }

        for (int i = 0; i < studentNames.Count; i++)
        {
            double average = (studentGrade1[i] + studentGrade2[i] + studentGrade3[i]) / 3.0;

            Console.WriteLine("\nName: " + studentNames[i]);
            Console.WriteLine("Grades: " + studentGrade1[i] + ", " + studentGrade2[i] + ", " + studentGrade3[i]);
            Console.WriteLine("Average: " + average.ToString("0.00"));
        }
    }

    private void ComputeAverage()
    {
        Console.WriteLine("\n===== CLASS AVERAGE =====");
        if (studentNames.Count == 0)
        {
            Console.WriteLine("Overall Average Grade: 0.00");
            return;
        }

        double totalClassSum = 0;

        for (int i = 0; i < studentNames.Count; i++)
        {
            double studentAverage = (studentGrade1[i] + studentGrade2[i] + studentGrade3[i]) / 3.0;
            totalClassSum = totalClassSum + studentAverage;
        }

        double overallAverage = totalClassSum / studentNames.Count;
        Console.WriteLine("Overall Average Grade: " + overallAverage.ToString("0.00"));
    }

    private void FindHighestGrade()
    {
        Console.WriteLine("\n===== HIGHEST GRADE =====");
        if (studentNames.Count == 0)
        {
            Console.WriteLine("No students available.");
            return;
        }

        string topStudent = studentNames[0];
        double highestGrade = studentGrade1[0];

        for (int i = 0; i < studentNames.Count; i++)
        {
            if (studentGrade1[i] > highestGrade)
            {
                highestGrade = studentGrade1[i];
                topStudent = studentNames[i];
            }
            if (studentGrade2[i] > highestGrade)
            {
                highestGrade = studentGrade2[i];
                topStudent = studentNames[i];
            }
            if (studentGrade3[i] > highestGrade)
            {
                highestGrade = studentGrade3[i];
                topStudent = studentNames[i];
            }
        }

        Console.WriteLine("Top Student: " + topStudent);
        Console.WriteLine("Highest Grade: " + highestGrade);
    }
}


