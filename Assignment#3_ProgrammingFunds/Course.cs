using System;

namespace Assignment_3_ProgrammingFunds // Matches your folder name
{
    public class Course
    {
        // 1. Private fields (Encapsulation)
        private string courseCode;
        private string courseName;
        private int credits;

        // 2. Public properties
        public string CourseCode
        {
            get { return courseCode; }
            set { courseCode = value; }
        }

        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }

        public int Credits
        {
            get { return credits; }
            set { credits = value; }
        }

    }
}