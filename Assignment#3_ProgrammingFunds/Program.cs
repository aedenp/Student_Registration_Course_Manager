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

            }    
    }
}