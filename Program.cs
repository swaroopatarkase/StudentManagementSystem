
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string Course { get; set; } = "";
    public double Marks { get; set; }

    public string Grade
    {
        get
        {
            if (Marks >= 90) return "A";
            if (Marks >= 75) return "B";
            if (Marks >= 60) return "C";
            if (Marks >= 40) return "D";
            return "Fail";
        }
    }
}

class Program
{
    static List<Student> students = new List<Student>();
    static string filePath = "students.json";

    static void Main()
    {
        LoadStudents();

        while (true)
        {
            Console.WriteLine("\n===== STUDENT MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Update Student");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. Exit");

            Console.Write("Enter your choice: ");

            try
            {
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;

                    case 2:
                        ViewStudents();
                        break;

                    case 3:
                        SearchStudent();
                        break;

                    case 4:
                        UpdateStudent();
                        break;

                    case 5:
                        DeleteStudent();
                        break;

                    case 6:
                        SaveStudents();
                        Console.WriteLine("Thank you!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid number.");
            }
        }
    }

    static void AddStudent()
    {
        try
        {
            Student s = new Student();

            Console.Write("Enter Student ID: ");
            s.Id = Convert.ToInt32(Console.ReadLine());

            if (students.Any(x => x.Id == s.Id))
            {
                Console.WriteLine("Student ID already exists!");
                return;
            }

            Console.Write("Enter Name: ");
            s.Name = Console.ReadLine() ?? "";

            Console.Write("Enter Age: ");
            s.Age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Course: ");
            s.Course = Console.ReadLine() ?? "";

            Console.Write("Enter Marks: ");
            s.Marks = Convert.ToDouble(Console.ReadLine());

            if (s.Age <= 0 || s.Marks < 0 || s.Marks > 100)
            {
                Console.WriteLine("Invalid age or marks!");
                return;
            }

            students.Add(s);
            SaveStudents();

            Console.WriteLine("Student added successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter correct values.");
        }
    }

    static void ViewStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No student records found.");
            return;
        }

        foreach (Student s in students)
        {
            Console.WriteLine("\n-----------------------");
            Console.WriteLine($"ID: {s.Id}");
            Console.WriteLine($"Name: {s.Name}");
            Console.WriteLine($"Age: {s.Age}");
            Console.WriteLine($"Course: {s.Course}");
            Console.WriteLine($"Marks: {s.Marks}");
            Console.WriteLine($"Grade: {s.Grade}");
        }
    }

    static void SearchStudent()
    {
        Console.Write("Enter Student ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Student? s = students.FirstOrDefault(x => x.Id == id);

        if (s != null)
        {
            Console.WriteLine($"Name: {s.Name}");
            Console.WriteLine($"Course: {s.Course}");
            Console.WriteLine($"Marks: {s.Marks}");
            Console.WriteLine($"Grade: {s.Grade}");
        }
        else
        {
            Console.WriteLine("Student not found!");
        }
    }

    static void UpdateStudent()
    {
        Console.Write("Enter Student ID to update: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Student? s = students.FirstOrDefault(x => x.Id == id);

        if (s != null)
        {
            Console.Write("Enter New Name: ");
            s.Name = Console.ReadLine() ?? "";

            Console.Write("Enter New Course: ");
            s.Course = Console.ReadLine() ?? "";

            Console.Write("Enter New Marks: ");
            double marks = Convert.ToDouble(Console.ReadLine());

            if (marks < 0 || marks > 100)
            {
                Console.WriteLine("Invalid marks!");
                return;
            }

            s.Marks = marks;
            SaveStudents();

            Console.WriteLine("Student updated successfully!");
        }
        else
        {
            Console.WriteLine("Student not found!");
        }
    }

    static void DeleteStudent()
    {
        Console.Write("Enter Student ID to delete: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Student? s = students.FirstOrDefault(x => x.Id == id);

        if (s != null)
        {
            students.Remove(s);
            SaveStudents();

            Console.WriteLine("Student deleted successfully!");
        }
        else
        {
            Console.WriteLine("Student not found!");
        }
    }

    static void SaveStudents()
    {
        string json = JsonSerializer.Serialize(
            students,
            new JsonSerializerOptions { WriteIndented = true }
        );

        File.WriteAllText(filePath, json);
    }

    static void LoadStudents()
    {
        if (File.Exists(filePath))
        {
            try
            {
                string json = File.ReadAllText(filePath);

                students = JsonSerializer.Deserialize<List<Student>>(json)
                           ?? new List<Student>();
            }
            catch (JsonException)
            {
                Console.WriteLine("Student data file is invalid.");
            }
        }
    }
}

