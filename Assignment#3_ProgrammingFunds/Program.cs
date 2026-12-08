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
                Console.WriteLine("\n************** Register New Student **************");
                Console.Write("Enter Student ID: ");
                if (!int.TryParse(Console.ReadLine(), out int studentID))
                {
                    throw new FormatException("Student ID must be a number.");
                }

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

                // ADDED: Ask for Program Name
                Console.Write("Enter Program Name: ");
                string programName = Console.ReadLine() ?? "";

                // UPDATED: Pass programName into the constructor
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
            // Create student and course lists:
            List<Student> students = new List<Student>();
            List<Course> courses = new List<Course>();

            bool running = true;
            // Main menu loop:
            while (running)
            {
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

                // User choise switch statement:
                switch (choice)
                {
                    case "1":
                        RegisterStudent(students);
                        break;

                    case "2":
                        Console.WriteLine("Add Course selected.");
                        break;

                    case "3":
                        Console.WriteLine("Enroll Student in a Course selected.");
                        break;
                        
                    case "4":
                        DisplayAllStudents(students);
                        break;

                    case "5":
                        DisplayAllCourses(courses);
                        break;

                    case "6":
                        Console.WriteLine("Generate Student Registration Report selected.");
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

        // Displays all registered Students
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

        // Displays all registered Courses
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
                Console.WriteLine("Error occured whiledisplaying courses: " + ex.Message);
            }
        }

       
        static Course FindCourseByCode(List<Course> courses, string code)
        {
            foreach (Course c in courses)
            {
                if (c.CourseCode.Equals(code, StringComparison.OrdinalIgnoreCase))
                {
                    return c;
                }
            }
            return null;
        }

        static void AddCourse(List<Course> courses)
        {
            Console.WriteLine("\n--- Add a Course ---");

            // 1. Get Course Code
            Console.Write("Enter Course Code: ");
            string code = Console.ReadLine().Trim();

            if (string.IsNullOrWhiteSpace(code))
            {
                Console.WriteLine("Error: Course code cannot be empty.");
                return;
            }

            // 2. Check for duplicates
            if (FindCourseByCode(courses, code) != null)
            {
                Console.WriteLine($"Error: A course with code '{code}' already exists.");
                return;
            }

            // 3. Get Course Name
            Console.Write("Enter Course Name: ");
            string name = Console.ReadLine().Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error: Course name cannot be empty.");
                return;
            }

            // 4. Get Credits (with Exception Handling)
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

            // 5. Create and add the course
            Course newCourse = new Course(code, name, credits);
            courses.Add(newCourse);

            Console.WriteLine("\nCourse added successfully!");
        }

    }
}