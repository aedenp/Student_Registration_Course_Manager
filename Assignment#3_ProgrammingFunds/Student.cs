using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_3_ProgrammingFunds
{
    public class Student
    {
        private int studentID;
        private string firstName;
        private string lastName;
        private string email;

        // Public classes for encapsulation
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

        // New object:
        public Student(int studentID, string firstName, string lastName, string email)
        {
            StudentID = studentID;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
        }

        // display student info:
        public void DisplayStudentInfo()
        {
            Console.WriteLine("**************************************");
            Console.WriteLine("Student ID: " + StudentID);
            Console.WriteLine("Name: " + FirstName + " " + LastName);
            Console.WriteLine("Email: " + Email);
            Console.WriteLine("**************************************");
        }
    }
}
