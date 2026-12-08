using System;
using System.Collections.Generic;

namespace Assignment_3_ProgrammingFunds
{
    public class Student
    {
        private int studentID;
        private string firstName;
        private string lastName;
        private string email;
        private string programName;
        private List<string> registeredCourses;

        // Public properties for encapsulation
        public int StudentID
        {   
            get {return studentID;}
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Student ID must be greater than zero. Verify your input.");
                studentID = value;
            }
        }
        public string FirstName
        {
            get {return firstName;}
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("First name can't be left blank.");
                firstName = value.Trim();
            }
        }
        public string LastName
        {
            get {return lastName;}
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Last name can't be left blank.");
                lastName = value.Trim();
            }
        }

        // ADDED: ProgramName property
        public string ProgramName
        {
            get { return programName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Program name can't be left blank.");
                programName = value.Trim();
            }
        }

        // ADDED: Property to access courses
        public List<string> RegisteredCourses
        {
            get { return registeredCourses; }
        }
        public string Email
        {
            get {return email;}
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains("@") || !value.Contains("."))
                    throw new ArgumentException("Email address is not valid.");
                email = value.Trim();
            }
        }

        // UPDATED: Constructor now takes programName
        public Student(int studentID, string firstName, string lastName, string email, string programName)
        {
            StudentID = studentID;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            ProgramName = programName;
            registeredCourses = new List<string>(); // Initialize the list
        }

        // ADDED: EnrollInCourse method
        public void EnrollInCourse(string courseCode)
        {
            registeredCourses.Add(courseCode);
        }

        // UPDATED: Display method now shows program and courses
        public void DisplayStudentInfo()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("Student ID: " + StudentID);
            Console.WriteLine("Name: " + FirstName + " " + LastName);
            Console.WriteLine("Email: " + Email);
            Console.WriteLine("Program: " + ProgramName);

            if (registeredCourses.Count > 0)
            {
                Console.WriteLine("Courses: " + string.Join(", ", registeredCourses));
            }
            else
            {
                Console.WriteLine("Courses: None");
            }
            Console.WriteLine("**********************************************");
        }
    }
}
