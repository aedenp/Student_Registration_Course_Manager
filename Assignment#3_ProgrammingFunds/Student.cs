using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_3_ProgrammingFunds
{
    internal class Student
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
    }
}
