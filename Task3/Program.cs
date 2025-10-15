using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Xml.Linq;

namespace ConsoleApp21
{
    //                        ============================>> class StudentManager <<==================================
    class StudentManager
    {

        public List<Student> _Students = new List<Student>();
        public List<Course> _Courses = new List<Course>();
        public List<Instructor> _Instructors = new List<Instructor>();

        public StudentManager(List<Student> students, List<Course> courses, List<Instructor> instructors)
        {
            _Students = students;
            _Courses = courses;
            _Instructors = instructors;
        }

        public bool AddStudent(Student student)
        {

            foreach (var student1 in _Students)
            {
                if (student1._StudentId == student._StudentId && student1._StudentName == student._StudentName)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n>>>>>>The Student {student._StudentName} is here");
                    return false;
                }
            }
            _Students.Add(student);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n>>>>>> The Student {student._StudentName} added successfully! <<<<<<<<");
            Console.Write(student.PrintDetails());
            return true;
        }
        public bool AddCourse(Course course)
        {

            foreach (var course1 in _Courses)
            {
                if (course1._Title == course._Title && course1._CourseID == course._CourseID)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n>>>>>>The Course {course._Title} is here");
                    return false;
                }
            }
            _Courses.Add(course);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Course {course._Title} added successfully!");
            Console.Write(course.PrintDetails());
            return true;
        }
        public bool AddInstructor(Instructor instructor)
        {
            foreach (var instructor1 in _Instructors)
            {
                if (instructor1._InstructorId == instructor._InstructorId && instructor1._InstructorName == instructor._InstructorName)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n>>>>>>The Instructor {instructor._InstructorName} is here");
                    return false;
                }
            }

            _Instructors.Add(instructor);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n>>>>>> The Instructor {instructor._InstructorName} added successfully! <<<<<<<<");

            return true;
        }

        public Student? FindStudentIdOrName(int studentId, string studentname)
        {

            foreach (var student in _Students)
            {
                if (student._StudentId == studentId && student._StudentName == studentname)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"\n>>>>The Student {studentname} is here");
                    Console.WriteLine(student.PrintDetails());
                    return student;
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n>>>>>The Student {studentname} is not here");
            return null;
        }
        public Course? FindCourseIdOrName(int courseId, string courseTitle)
        {

            foreach (var course in _Courses)
            {
                if (course._CourseID == courseId && course._Title == courseTitle)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"\n>>>>The Course {courseTitle} is here");
                    Console.WriteLine(course.PrintDetails());
                    return course;
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n>>>>>The Course {courseTitle} is not here");
            return null;
        }

        public Instructor? FindInstructor(int instructorId, string instructorName)
        {
            foreach (var instructor in _Instructors)
            {
                if (instructor._InstructorId == instructorId && instructor._InstructorName == instructorName)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"\n>>>>The Instructor {instructorName} is here");
                    Console.WriteLine(instructor.PrintDetails());
                    return instructor;
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n>>>>>The instructorId {instructorId} is not here");

            return null;
        }
        public void ShowAllStudents()
        {

            int Index = 1;

            if (_Students.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n>>>>>>> No Students Found ");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n========= ShowAllStudents =========");
            foreach (var student in _Students)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n\nStudent {Index}");
                Console.WriteLine(student.PrintDetails());
                Index++;
            }
        }
        public void ShowAllCourses()
        {

            int Index = 1;

            if (_Courses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n>>>>>>>  No Courses Found ");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n========= ShowAllCourses =========");
            foreach (var course in _Courses)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n\nCourses {Index}");
                Console.WriteLine(course.PrintDetails());
                Index++;
            }
        }

        public void ShowAllInstructors()
        {

            int Index = 1;

            if (_Instructors.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n>>>>>>> No Instructor Found ");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n========= ShowAllInstructors =========");
            foreach (var instructor in _Instructors)
            {

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n\nInstructors {Index}");
                Console.WriteLine(instructor.PrintDetails());
                Index++;
            }
        }

        // ==========>> Bonus <<============
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = null;
            foreach (var s in _Students)
            {
                if (s._StudentId == studentId)
                {
                    student = s;
                    break;
                }
            }


            Course course = null;
            foreach (var c in _Courses)
            {
                if (c._CourseID == courseId)
                {
                    course = c;
                    break;
                }
            }
            if (student == null || course == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n>>>>>The Student or the Course was not found");

                return false;
            }

            bool Result = student.Enroll(course);
            return Result;
        }

        public string InstructorNamebyCourseName(string CourseTitle)
        {

            string Result = " ";
            foreach (var instructor in _Instructors)
            {
                if (instructor._Specialization == CourseTitle)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Result = "\n>>>>The Instructor in Course is : " + instructor._InstructorName;
                    Console.WriteLine(instructor.PrintDetails());
                    return Result;
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Result = "\n>>>>The Instructor is not The Course";
            return Result;
        }
    }

    //                        ============================>> class Course <<==================================
    class Course
    {
        public int _CourseID;
        public string _Title;
        public Instructor _Instructor;

        public Course(int courseID, string title, Instructor instructor)
        {
            _CourseID = courseID;
            _Title = title;
            _Instructor = instructor;
        }

        public string PrintDetails()
        {
            string Result = " ";

            Result = $"\nCourseID : {_CourseID} \nTitle : {_Title} \nInstructor : {_Instructor._InstructorName}";
            return Result;
        }
    }

    //                               ===============================>> class Instructor <<=================================
    class Instructor
    {
        public int _InstructorId;
        public string _InstructorName;
        public string _Specialization;

        public Instructor(int instructorId, string instructorName, string specialization)
        {
            _InstructorId = instructorId;
            _InstructorName = instructorName;
            _Specialization = specialization;
        }
        public string PrintDetails()
        {
            string Result = " ";

            Result = $"\nInstructorId : {_InstructorId} \n_IstructorName : {_InstructorName} \nSpecialization : {_Specialization}";
            return Result;
        }
    }

    //                               ===============================>> class Student <<===============================
    class Student
    {
        public int _StudentId;
        public string _StudentName;
        public int _Age;
        List<Course> Courses = new List<Course>();

        public Student(int studentId, string studentName, int age, List<Course> courses)
        {
            _StudentId = studentId;
            _StudentName = studentName;
            _Age = age;
            Courses = courses;
        }
        public bool Enroll(Course course)
        {
            if (Courses.Contains(course))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n>>>>>The Student is Enroll in Course Befor Than.");
                return false;
            }
            Courses.Add(course);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n>>>>>The Student is Enroll in Course successfully!!");
            return true;
        }
        public string PrintDetails()
        {
            string Result = " ";
            Result = $"\nStudentID : {_StudentId} \nStudentName : {_StudentName} \nAge : {_Age}";

            return Result;
        }
    }
    internal class Program
    {

        //                        ===============================> The Functions Print Result <===============================
        static void AddStudent(StudentManager studentManager)
        {
            int StId;
            string StName;
            int StAge;
            List<Course> courses = new List<Course>();

            Console.Write("\nPlase enter StudentId : ");
            StId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Plase enter StudentName : ");
            StName = Console.ReadLine();

            Console.Write("Plase enter StudentAge : ");
            StAge = Convert.ToInt32(Console.ReadLine());

            Student student = new Student(StId, StName, StAge, courses);
            studentManager.AddStudent(student);

        }

        static void AddInstructorId(StudentManager studentManager)
        {
            int InId = 0;
            string Spec = "";
            string InName = "";

            Console.Write("\nPlase enter InstructorId : ");
            InId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Plase enter InstructorName : ");
            InName = Console.ReadLine();

            Console.Write("Plase enter Specialization : ");
            Spec = Console.ReadLine();

            Instructor instructor = new Instructor(InId, InName, Spec);
            studentManager.AddInstructor(instructor);
            Console.Write(instructor.PrintDetails());
        }

        static void AddCourse(StudentManager studentManager)
        {

            int CurId;
            string CurTitle;

            Console.Write("\nPlase enter CourseId : ");
            CurId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Plase enter CourseTitle : ");
            CurTitle = Console.ReadLine();

            int InsId;
            string InsName;
            string InsSpec;

            Console.Write("\nPlease enter InstructorId for this Course: ");
            InsId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Please enter Instructor Name: ");
            InsName = Console.ReadLine();

            Console.Write("Please enter Instructor Specialization: ");
            InsSpec = Console.ReadLine();

            Instructor instrc = null;

            foreach (var ins in studentManager._Instructors)
            {
                if (ins._InstructorId == InsId && ins._InstructorName == InsName)
                {
                    instrc = ins;
                    break;
                }
            }

            if (instrc != null)
            {
                Course course = new Course(CurId, CurTitle, instrc);
                studentManager.AddCourse(course);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n>>>> The Instructor is not here!! ");
            }
        }

        static void FindStudent(StudentManager studentManager)
        {
            int StId;
            string StName;

            Console.Write("\nPlase enter StudentId : ");
            StId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Plase enter StudentName : ");
            StName = Console.ReadLine();

            studentManager.FindStudentIdOrName(StId, StName);
        }

        static void FindCourse(StudentManager studentManager)
        {
            int CorId;
            string Cortit;

            Console.Write("\nPlase enter CourseId : ");
            CorId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Plase enter CourseTitle : ");
            Cortit = Console.ReadLine();

            studentManager.FindCourseIdOrName(CorId, Cortit);
        }

        static void FindInstructors(StudentManager studentManager)
        {
            int InId;
            string InName;

            Console.Write("\nPlase enter InstructorsId : ");
            InId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Plase enter InstructorsName : ");
            InName = Console.ReadLine();

            studentManager.FindInstructor(InId, InName);
        }

        static void PrintEnroll(StudentManager studentManager)
        {
            Console.Write("\nPlase enter StudentId : ");
            int sId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Plase enter CourseId : ");
            int cId = Convert.ToInt32(Console.ReadLine());

            studentManager.EnrollStudentInCourse(sId, cId);

        }

        static void PrintInstructorNamebyCourseName(StudentManager studentManager)
        {
            string CurTitle;
            Console.Write("Plase enter CourseTitle : ");
            CurTitle = Console.ReadLine();


            Console.WriteLine(studentManager.InstructorNamebyCourseName(CurTitle));
        }

        //                        ===============================> The Function Main <===============================

        static void Main(string[] args)
        {

            List<Instructor> instructorsList = new List<Instructor>();
            List<Student> studentsList = new List<Student>();
            List<Course> coursesList = new List<Course>();

            StudentManager studentManager = new StudentManager(studentsList, coursesList, instructorsList);

            while (true)
            {
                int chack = 0;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n===============================================");
                Console.WriteLine("          <!> STUDENT MANAGEMENT SYSTEM <!>   ");
                Console.WriteLine("===============================================");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("1.  Add Student              ");
                Console.WriteLine("2.  Add Instructor           ");
                Console.WriteLine("3.  Add Course               ");
                Console.WriteLine("4.  Chack Student Enroll in Course ");
                Console.WriteLine("5.  Show All Students        ");
                Console.WriteLine("6.  Show All Courses         ");
                Console.WriteLine("7.  Show All Instructors     ");
                Console.WriteLine("8.  Find the student         ");
                Console.WriteLine("9.  Fine the course          ");
                Console.WriteLine("10. Fine the Instructors     ");
                Console.WriteLine("11. Print InstructorName by CourseName ");
                Console.WriteLine("12. Exit                     ");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("\nPlase Enter Chack Number : ");
                chack = Convert.ToInt32(Console.ReadLine());

                switch (chack)
                {
                    case 1:
                        AddStudent(studentManager);
                        break;
                    case 2:
                        AddInstructorId(studentManager);
                        break;
                    case 3:
                        AddCourse(studentManager);
                        break;
                    case 4:
                        PrintEnroll(studentManager);
                        break;
                    case 5:
                        studentManager.ShowAllStudents();
                        break;
                    case 6:
                        studentManager.ShowAllCourses();
                        break;
                    case 7:
                        studentManager.ShowAllInstructors();
                        break;
                    case 8:
                        FindStudent(studentManager);

                        break;
                    case 9:
                        FindCourse(studentManager);
                        break;
                    case 10:
                        FindInstructors(studentManager);
                        break;
                    case 11:
                        PrintInstructorNamebyCourseName(studentManager);
                        break;
                    case 12:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nExiting program... Goodbye");
                        return;
                    case > 12:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("\n===>>Plase enter Rang 1:12");
                        break;
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n\nPlase =>> \"Enter\" ");
                Console.ReadKey();
                Console.Clear();

            }
        }
    }
}
