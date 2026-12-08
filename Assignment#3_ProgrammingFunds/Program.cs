using System;
using System.Text;
using System.Collections.Generic;

namespace Assignment_3_ProgrammingFunds
{
    class Program
    {
        // Handles the registration of a new student
        public static void RegisterStudent(List<Student> students)
        {
            try
            {
                Console.WriteLine("\n************** Register New Student **************");
                Console.Write("Enter Student ID: ");

                // Validate that the ID is a valid integer
                if (!int.TryParse(Console.ReadLine(), out int studentID))
                {
                    throw new FormatException("Student ID must be a number.");
                }

                // Check for duplicate Student IDs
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

                Console.Write("Enter Program Name: ");
                string programName = Console.ReadLine() ?? "";

                // Create the new student object and add it to the list
                Student newStudent = new Student(studentID, firstName, lastName, email, programName);
                students.Add(newStudent);
                Console.WriteLine("Student registered successfully.");
            }
            catch (FormatException ex) { Console.WriteLine("Input Error: " + ex.Message); }
            catch (ArgumentException ex) { Console.WriteLine("Registration Error: " + ex.Message); }
            catch (Exception ex) { Console.WriteLine("Unexpected Error occured: " + ex.Message); }
        }

        static void Main(string[] args)
        {
            // Initialize lists to store multiple Student and Course objects
            List<Student> students = new List<Student>();
            List<Course> courses = new List<Course>();

            bool running = true;

            // Main application loop
            while (running)
            {
                // Display the main menu
                Console.WriteLine("**********************************************");
                Console.WriteLine("         STUDENT REGISTRATION SYSTEM");
                Console.WriteLine("**********************************************");
                Console.WriteLine("  1. Register a Student");
                Console.WriteLine("  2. Add a Course");
                Console.WriteLine("  3. Enroll Student in a Course");
                Console.WriteLine("  4. Display All Students");
                Console.WriteLine("  5. Display All Courses");
                Console.WriteLine("  6. Generate Student Registration Report");
                Console.WriteLine("  7. Exit Menu");
                Console.WriteLine("**********************************************");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine() ?? "";

                // Process the user's menu selection
                switch (choice)
                {
                    case "1":
                        RegisterStudent(students);
                        break;

                    case "2":
                        AddCourse(courses);
                        break;

                    case "3":
                        EnrollStudent(students, courses);
                        break;

                    case "4":
                        DisplayAllStudents(students);
                        break;

                    case "5":
                        DisplayAllCourses(courses);
                        break;

                    case "6":
                        GenerateReport(students, courses);
                        break;

                    case "7":
                        running = false;
                        Console.WriteLine("Thank you for using the system!    - Aeden & Dale");
                        break;

                    default:
                        Console.WriteLine("This option is not implemented yet.");
                        break;
                }
            }
        }

        // Loops through the students list and displays each student's info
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

        // Loops through the courses list and displays each course's info
        public static void DisplayAllCourses(List<Course> courses)
        {
            try
            {
                Console.WriteLine("************** Registered Courses **************");
                if (courses.Count == 0)
                {
                    Console.WriteLine("No courses have been added yet, add a course to continue.");
                    return;
                }
                foreach (Course course in courses)
                {
                    course.DisplayCourseInfo();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occured while displaying courses: " + ex.Message);
            }
        }

        // Helper method to search for a course by its course code
        static Course FindCourseByCode(List<Course> courses, string code)
        {
            foreach (Course c in courses)
            {
                // StringComparison.OrdinalIgnoreCase makes the search case-insensitive
                if (c.CourseCode.Equals(code, StringComparison.OrdinalIgnoreCase))
                {
                    return c;
                }
            }
            return null;
        }

        // Handles adding a new course to the system
        static void AddCourse(List<Course> courses)
        {
            Console.WriteLine("\n--- Add a Course ---");

            // 1. Get and validate Course Code
            Console.Write("Enter Course Code: ");
            string code = Console.ReadLine().Trim();

            if (string.IsNullOrWhiteSpace(code))
            {
                Console.WriteLine("Error: Course code cannot be empty.");
                return;
            }

            // 2. Check for duplicate course codes
            if (FindCourseByCode(courses, code) != null)
            {
                Console.WriteLine($"Error: A course with code '{code}' already exists.");
                return;
            }

            // 3. Get and validate Course Name
            Console.Write("Enter Course Name: ");
            string name = Console.ReadLine().Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error: Course name cannot be empty.");
                return;
            }

            // 4. Get and validate Credits using exception handling
            int credits;
            try
            {
                Console.Write("Enter Credits (1-6): ");
                credits = int.Parse(Console.ReadLine());

                if (credits < 1 || credits > 6)
                {
                    Console.WriteLine("Error: Credits must be a number between 1 and 6.");
                    return;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Credits must be a valid number. (Letters are not allowed)");
                return;
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: That number is too large.");
                return;
            }

            // 5. Create the new course object and add it to the list
            Course newCourse = new Course(code, name, credits);
            courses.Add(newCourse);

            Console.WriteLine("\nCourse added successfully!");
        }

        // Handles enrolling a student in a specific course
        public static void EnrollStudent(List<Student> students, List<Course> courses)
        {
            Console.WriteLine("\n--- Enroll Student in a Course ---");

            // 1. Find the student
            Console.Write("Enter Student ID: ");
            if (!int.TryParse(Console.ReadLine(), out int studentID))
            {
                Console.WriteLine("Error: Invalid ID format.");
                return;
            }

            Student targetStudent = null;
            foreach (Student s in students)
            {
                if (s.StudentID == studentID) { targetStudent = s; break; }
            }

            if (targetStudent == null)
            {
                Console.WriteLine("Error: Student not found.");
                return;
            }

            // 2. Find the course
            Console.Write("Enter Course Code: ");
            string courseCode = Console.ReadLine().Trim();

            Course targetCourse = FindCourseByCode(courses, courseCode);

            if (targetCourse == null)
            {
                Console.WriteLine("Error: Course not found.");
                return;
            }

            // 3. Prevent duplicate enrollments
            if (targetStudent.RegisteredCourses.Contains(targetCourse.CourseCode))
            {
                Console.WriteLine("Error: Student is already enrolled in this course.");
                return;
            }

            // 4. Enroll the student
            targetStudent.EnrollInCourse(targetCourse.CourseCode);
            Console.WriteLine($"\nSuccess! {targetStudent.FirstName} {targetStudent.LastName} successfully enrolled in {targetCourse.CourseName}!");
        }

        // Generates a formatted report of all students using StringBuilder
        public static void GenerateReport(List<Student> students, List<Course> courses)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students have been registered yet.");
                return;
            }

            // Initialize the StringBuilder to build the report text
            StringBuilder sb = new StringBuilder();

            // Append the report header
            sb.AppendLine("========================================");
            sb.AppendLine("       STUDENT REGISTRATION REPORT");
            sb.AppendLine("========================================");

            // Loop through each student to build their section of the report
            foreach (Student s in students)
            {
                sb.AppendLine($"\nStudent ID: {s.StudentID}");
                sb.AppendLine($"Name: {s.FirstName} {s.LastName}");
                sb.AppendLine($"Email: {s.Email}");
                sb.AppendLine($"Program: {s.ProgramName}");
                sb.AppendLine("\nRegistered Courses:");

                // Check if the student has any courses registered
                if (s.RegisteredCourses.Count == 0)
                {
                    sb.AppendLine("- No courses registered");
                }
                else
                {
                    // Loop through the student's courses and find their names
                    foreach (string code in s.RegisteredCourses)
                    {
                        Course c = FindCourseByCode(courses, code);
                        if (c != null) sb.AppendLine($"- {c.CourseCode} - {c.CourseName}");
                        else sb.AppendLine($"- {code}");
                    }
                }
                sb.AppendLine("\n----------------------------------------");
            }

            // Print the final report to the console
            Console.WriteLine(sb.ToString());
        }
    }
}