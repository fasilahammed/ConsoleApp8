using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int CourseId { get; set; }
    }

    
    class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
    }

  
    class StudentManager
    {
        private List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            students.Add(student);
            Console.WriteLine($"Student {student.Name} added successfully!");
        }

        public void ViewStudents(List<Course> courses)
        {
            Console.WriteLine("\n--- Student List ---");
            foreach (var s in students)
            {
                var course = courses.FirstOrDefault(c => c.CourseId == s.CourseId);
                Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Age: {s.Age}, Course: {course?.CourseName ?? "N/A"}");
            }
        }

        public void UpdateStudent(int id, string newName, int newAge, int newCourseId)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                student.Name = newName;
                student.Age = newAge;
                student.CourseId = newCourseId;
                Console.WriteLine("Student updated successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }
        }

        public void DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine("Student deleted successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }
        }

        public void FindStudentsAboveAge(int age)
        {
            var result = students.Where(s => s.Age > age).ToList();
            Console.WriteLine($"\nStudents older than {age}:");
            foreach (var s in result)
            {
                Console.WriteLine($"{s.Name}, Age: {s.Age}");
            }
        }

        public void FindStudentsInCourse(int courseId, List<Course> courses)
        {
            var result = from s in students
                         join c in courses on s.CourseId equals c.CourseId
                         where c.CourseId == courseId
                         select new { s.Name, s.Age, c.CourseName };

            Console.WriteLine($"\nStudents in Course ID {courseId}:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Name} (Age: {item.Age}) - {item.CourseName}");
            }
        }
    }

 
    class CourseManager
    {
        private List<Course> courses = new List<Course>();

        public void AddCourse(Course course)
        {
            courses.Add(course);
            Console.WriteLine($"Course {course.CourseName} added successfully!");
        }

        public void ViewCourses()
        {
            Console.WriteLine("\n--- Course List ---");
            foreach (var c in courses)
            {
                Console.WriteLine($"ID: {c.CourseId}, Name: {c.CourseName}");
            }
        }

        public List<Course> GetAllCourses()
        {
            return courses;
        }
    }

 
    static void Main(string[] args)
    {
        CourseManager courseManager = new CourseManager();
        StudentManager studentManager = new StudentManager();

    
        courseManager.AddCourse(new Course { CourseId = 1, CourseName = "C# Basics" });
        courseManager.AddCourse(new Course { CourseId = 2, CourseName = "ASP.NET Core" });
        courseManager.AddCourse(new Course { CourseId = 3, CourseName = "Database Systems" });

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n==== Student & Course Management ====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3. Update Student");
            Console.WriteLine("4. Delete Student");
            Console.WriteLine("5. Add Course");
            Console.WriteLine("6. View Courses");
            Console.WriteLine("7. Find Students Above Age");
            Console.WriteLine("8. Find Students in a Course");
            Console.WriteLine("9. Exit");
            Console.Write("Choose an option: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Student ID: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Enter Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter Age: ");
                    int age = int.Parse(Console.ReadLine());
                    Console.Write("Enter Course ID: ");
                    int courseId = int.Parse(Console.ReadLine());
                    studentManager.AddStudent(new Student { Id = id, Name = name, Age = age, CourseId = courseId });
                    break;

                case 2:
                    studentManager.ViewStudents(courseManager.GetAllCourses());
                    break;

                case 3:
                    Console.Write("Enter Student ID to update: ");
                    int upId = int.Parse(Console.ReadLine());
                    Console.Write("Enter New Name: ");
                    string newName = Console.ReadLine();
                    Console.Write("Enter New Age: ");
                    int newAge = int.Parse(Console.ReadLine());
                    Console.Write("Enter New Course ID: ");
                    int newCourseId = int.Parse(Console.ReadLine());
                    studentManager.UpdateStudent(upId, newName, newAge, newCourseId);
                    break;

                case 4:
                    Console.Write("Enter Student ID to delete: ");
                    int delId = int.Parse(Console.ReadLine());
                    studentManager.DeleteStudent(delId);
                    break;

                case 5:
                    Console.Write("Enter Course ID: ");
                    int cId = int.Parse(Console.ReadLine());
                    Console.Write("Enter Course Name: ");
                    string cName = Console.ReadLine();
                    courseManager.AddCourse(new Course { CourseId = cId, CourseName = cName });
                    break;

                case 6:
                    courseManager.ViewCourses();
                    break;

                case 7:
                    Console.Write("Enter Age: ");
                    int searchAge = int.Parse(Console.ReadLine());
                    studentManager.FindStudentsAboveAge(searchAge);
                    break;

                case 8:
                    Console.Write("Enter Course ID: ");
                    int searchCourseId = int.Parse(Console.ReadLine());
                    studentManager.FindStudentsInCourse(searchCourseId, courseManager.GetAllCourses());
                    break;

                case 9:
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }
}
