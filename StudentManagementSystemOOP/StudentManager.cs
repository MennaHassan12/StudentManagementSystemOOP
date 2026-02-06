using System;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using System.Text;

namespace StudentManagementSystemOOP
{
    internal class StudentManager
    {
        public List<Student> Students = new List<Student>();
        public List<Course> Courses = new List<Course>();
        public List<Instructor> Instructors = new List<Instructor>();

        public bool AddStudent(Student studentName)
        {
            for (int i = 0 ; i < Students.Count;i++)
                {
                if (Students[i].StudentId == studentName.StudentId) return false;

            }
            Students.Add(studentName);
            return true;
        }

        public bool AddInstructor(Instructor instructorName)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructorName.InstructorId) return false;

            }
            Instructors.Add(instructorName);
            return true;

        }
        public bool AddCourse(Course courseName)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == courseName.CourseId) return false;

            }
            Courses.Add(courseName);
            return true;

        }

        public Course FindCourse(int id)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == id) return Courses[i];

            }
            return null;

        }

        public Student FindStudent(int id)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == id) return Students[i];

            }
            return null;
        }

        public Instructor FindInstructor(int id)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId ==id) return Instructors[i];

            }
            return null;
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);

            if(student == null || course == null) return false;

            return student.Enroll(course);
        }

        public bool IsStudentEnrolledInCourse(int studentId,string courseName)
        {
            Student student = FindStudent(studentId);
            if (student == null) return false;

            for (int i = 0; i < student.Courses.Count; i++) {

                if (student.Courses[i].Title== courseName) return true;
            }
            return false;

        }

        public string GetInstructorNameByCourse(string courseName)
        {
            for(int i = 0;i<Courses.Count;i++)
            {
                if (Courses[i].Title == courseName) return Courses[i].Instructor.Name;
            }
            return "Course Not Found!";
        }
        public bool DeleteStudent(int studentId)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == studentId)
                {
                    Students.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
        public bool UpdateStudent(int studentId, string newName, int newAge)
        {
            Student student = FindStudent(studentId);
            if (student != null)
            {
                student.Name = newName;
                student.Age = newAge;
                return true;
            }
            return false;
        }

        public Course FindCourseByName(string title)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].Title == title)
                    return Courses[i];
            }
            return null; 
        }

        public Student FindStudentByName(string name)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].Name == name)
                    return Students[i];
            }
            return null; 
        }

    }
}
