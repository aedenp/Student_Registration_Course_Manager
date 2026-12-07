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
    }
}