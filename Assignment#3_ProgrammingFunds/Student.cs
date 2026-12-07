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
        {   get { return studentID; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Student ID must be greater than zero.");
                studentID = value;
            }
        }
        public string LastName
        {
            get { return lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Last name cannot be empty.");

                lastName = value.Trim();
            }
        }

    }
}
