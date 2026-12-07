using System;
using System.Collections.Generic;

namespace Assignment_3_ProgrammingFunds
{
    class Program
    {
        public static void RegisterStudent(List<Student> students)
        {
            try
            {
                Console.WriteLine("\n--- Register New Student ---");

                Console.Write("Enter Student ID: ");

                if (!int.TryParse(Console.ReadLine(), out int studentID))
                {
                    throw new FormatException("Student ID must be a number.");
                }

                // Checks for duplicated student ID's
                foreach (Student student in students)
                {
                    if (student.StudentID == studentID)
                    {
                        throw new ArgumentException("Student ID already exists.");
                    }
                }

                Console.Write("Enter First Name: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Enter Last Name: ");
                string lastName = Console.ReadLine() ?? "";

                Console.Write("Enter Email: ");
                string email = Console.ReadLine() ?? "";

                Student newStudent = new Student(studentID, firstName, lastName, email);
                students.Add(newStudent);
                Console.WriteLine("Student registered successfully.");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Input Error: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Registration Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error occured: " + ex.Message);
            }    
        }
        static void Main(string[] args)
        {
            // Create student and course lists:
            List<Student> students = new List<Student>();
            List<Course> courses = new List<Course>();

            bool running = true;
            // Main menu loop:
            while (running)
            {
                Console.WriteLine("*********************************************");
                Console.WriteLine("         STUDENT REGISTRATION SYSTEM");
                Console.WriteLine("*********************************************");
                Console.WriteLine("  1. Register a Student");
                Console.WriteLine("  2. Add a Course");
                Console.WriteLine("  3. Enroll Student in a Course");
                Console.WriteLine("  4. Display All Students");
                Console.WriteLine("  5. Display All Courses");
                Console.WriteLine("  6. Generate Student Registration Report");
                Console.WriteLine("  7. Exit");
                Console.WriteLine("*********************************************");
                Console.Write("Enter your choice: ");


        public static void DisplayAllStudents(List<Student> students)
        {
            try
            {
                Console.WriteLine("************** Registered Students **************");
                if (students.Count == 0)
                {
                    Console.WriteLine("No students are registered yet.");
                    return;
                }
                foreach (Student student in students)
                {
                    student.DisplayStudentInfo();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occured while displaying students: " + ex.Message);
            }
        }
    }
}