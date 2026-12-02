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

        // 3. Constructor
        public Course(string courseCode, string courseName, int credits)
        {
            this.courseCode = courseCode;
            this.courseName = courseName;
            this.credits = credits;
        }

        // Displays the course details
        public void DisplayCourseInfo()
        {
            Console.WriteLine($"Course Code : {CourseCode}");
            Console.WriteLine($"Course Name : {CourseName}");
            Console.WriteLine($"Credits     : {Credits}");
            Console.WriteLine(new string('-', 40));
        }

    }
}