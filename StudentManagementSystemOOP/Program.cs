namespace StudentManagementSystemOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager school = new StudentManager();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- Student Management System ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student by ID");
                Console.WriteLine("9. Find Course by ID");
                Console.WriteLine("10. Exit");
                Console.WriteLine("11. Check if the student enrolled in specific course");
                Console.WriteLine("12. Find instructor name by course name");
                Console.WriteLine("13. Update Student Information");
                Console.WriteLine("14. Delete Student");
                Console.WriteLine("15. Find Student by Name");
                Console.WriteLine("16. Find Course by Name");
                Console.Write("\nSelect an option: ");
                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.Write("Enter Student ID: ");
                        int inputId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Name: ");
                        string inputName = Console.ReadLine();
                        Console.Write("Enter Age: ");
                        int inputAge = Convert.ToInt32(Console.ReadLine());

                        Student newStudent = new Student(inputName, inputAge, inputId);
                        if (school.AddStudent(newStudent))
                            Console.WriteLine("Student added successfully.");
                        else
                            Console.WriteLine("Student ID already exists.");
                        break;

                    case "2":
                        Console.Write("Enter Instructor ID: ");
                        int inId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Name: ");
                        string inName = Console.ReadLine();
                        Console.Write("Enter Specialization: ");
                        string inSpec = Console.ReadLine();

                        Instructor newInstructor = new Instructor (inName , inId,inSpec );
                        if (school.AddInstructor(newInstructor))
                            Console.WriteLine("Instructor added successfully.");
                        else
                            Console.WriteLine("Instructor ID already exists.");
                        break;

                    case "3":
                        Console.Write("Enter Course ID: ");
                        int cId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Course Title: ");
                        string cTitle = Console.ReadLine();

                        Console.Write("Enter Instructor ID for this course: ");
                        int cInstructorId = Convert.ToInt32(Console.ReadLine());
                        Instructor courseInstructor = school.FindInstructor(cInstructorId);

                        if (courseInstructor != null)
                        {
                            Course newCourse = new Course (cTitle , cId,courseInstructor );
                            if (school.AddCourse(newCourse))
                                Console.WriteLine("Course added successfully!");
                            else
                                Console.WriteLine("Course ID already exists.");
                        }
                        else
                        {
                            Console.WriteLine("Instructor not found.");
                        }
                        break;

                    case "4":
                        Console.Write("Enter Student ID: ");
                        int enrollStudentId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Course ID: ");
                        int enrollCourseId = Convert.ToInt32(Console.ReadLine());
                        if (school.EnrollStudentInCourse(enrollStudentId, enrollCourseId)) Console.WriteLine("Student enrolled successfully!");

                        else
                             Console.WriteLine("Error, Check Id.");
                            break;

                    case "5":
                Console.WriteLine("\n--- All Students ---");
                        for (int i = 0; i < school.Students.Count; i++)
                        {
                            Console.WriteLine(school.Students[i].PrintDetails());
                        }

                        break;

            case "6":
                Console.WriteLine("\n--- All Courses ---");
                        for (int i = 0; i < school.Courses.Count; i++)
                        {
                            Console.WriteLine(school.Courses[i].PrintDetails());
                        }

                        
                break;

            case "7":
                Console.WriteLine("\n--- All Instructors ---");
                        for (int i = 0; i < school.Instructors.Count; i++)
                        {
                            Console.WriteLine(school.Instructors[i].PrintDetails());
                        }
                        
                break;

            case "8":
                Console.Write("Enter Student ID: ");
                int targetStudentId = Convert.ToInt32(Console.ReadLine());
                Student foundStudent = school.FindStudent(targetStudentId);
                        if (foundStudent != null) Console.WriteLine(foundStudent.PrintDetails()); 
                               
                        else
                            Console.WriteLine("Student not found."); 
                break;

            case "9":
                Console.Write("Enter Course ID: ");
                int targetCourseId = Convert.ToInt32(Console.ReadLine());
                Course foundCourse = school.FindCourse(targetCourseId);
                if(foundCourse != null ) Console.WriteLine(foundCourse.PrintDetails());
                        else
                            Console.WriteLine("Course not found.");
                break;

            case "10":
                        Console.WriteLine("Goodbye!");
                exit = true;
                break;

                    case "11":
                        Console.Write("Enter Student ID: ");
                        int studentIdCheck = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Course Name: ");
                        string courseNameCheck = Console.ReadLine();

                        if (school.IsStudentEnrolledInCourse(studentIdCheck, courseNameCheck))
                            Console.WriteLine("Student is enrolled in this course.");
                        else
                            Console.WriteLine("Student is NOT enrolled in this course.");
                        break;

                    case "12":
                        Console.Write("Enter Course Name: ");
                        string courseNameInstructor = Console.ReadLine();

                        string instructorName = school.GetInstructorNameByCourse(courseNameInstructor);
                        Console.WriteLine("Instructor: " + instructorName);
                        break;

                    case "13": 
                        Console.Write("Enter Student ID to update: ");
                        int updateId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter new name: ");
                        string newName = Console.ReadLine();
                        Console.Write("Enter new age: ");
                        int newAge = Convert.ToInt32(Console.ReadLine());

                        if (school.UpdateStudent(updateId, newName, newAge))
                            Console.WriteLine("Student info updated successfully.");
                        else
                            Console.WriteLine("Student not found.");
                        break;

                    case "14": 
                        Console.Write("Enter Student ID to delete: ");
                        int deleteId = Convert.ToInt32(Console.ReadLine());

                        if (school.DeleteStudent(deleteId))
                            Console.WriteLine("Student deleted successfully.");
                        else
                            Console.WriteLine("Student not found.");
                        break;

                    case "15": 
                        Console.Write("Enter Student Name: ");
                        string searchStudentName = Console.ReadLine();

                        Student foundStudentByName = school.FindStudentByName(searchStudentName);
                        if (foundStudentByName != null)
                        {
                            Console.WriteLine(foundStudentByName.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;

                    case "16": 
                        Console.Write("Enter Course Name: ");
                        string searchCourseName = Console.ReadLine();

                        Course foundCourseByName = school.FindCourseByName(searchCourseName);
                        if (foundCourseByName != null)
                        {
                            Console.WriteLine(foundCourseByName.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Course not found.");
                        }
                        break;

                    default:
                Console.WriteLine("Invalid option, try again.");
                break;
            }
            }
        }
    }
}
