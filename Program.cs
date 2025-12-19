using System;
using System.Collections.Generic;

class Student
{
    public string Name;
    public int Marks;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter number of students:");
        int n = int.Parse(Console.ReadLine());

        List<Student> students = new List<Student>();

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Enter name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter marks:");
            int marks = int.Parse(Console.ReadLine());

            students.Add(new Student { Name = name, Marks = marks });
        }

        DisplayStudents(students);
        PrintAverage(students);
        PrintTopper(students);
        PrintLowest(students);
    }

    static void DisplayStudents(List<Student> students)
    {
        Console.WriteLine("\n--- Student List ---");
        foreach (var s in students)
            Console.WriteLine($"{s.Name} : {s.Marks}");
    }

    static void PrintAverage(List<Student> students)
    {
        int sum = 0;
        foreach (var s in students)
            sum += s.Marks;

        double avg = (double)sum / students.Count;
        Console.WriteLine("Average Marks: " + avg);
    }

    static void PrintTopper(List<Student> students)
    {
        Student top = students[0];
        foreach (var s in students)
            if (s.Marks > top.Marks)
                top = s;

        Console.WriteLine($"Topper: {top.Name} ({top.Marks})");
    }

    static void PrintLowest(List<Student> students)
    {
        Student low = students[0];
        foreach (var s in students)
            if (s.Marks < low.Marks)
                low = s;

        Console.WriteLine($"Lowest: {low.Name} ({low.Marks})");
    }
}

