using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementSystemOOP
{
    internal class Student
    {
        public int StudentId {  get; set; }
        public string Name { get; set; }
        public int Age {  get; set; }
        public List<Course> Courses { get; set; }

        public Student(string name,int age,int id)
        {
                Name=name;
            Age=age;
            StudentId=id;
            Courses = new List<Course>();

        }

        public bool Enroll(Course course)
        {
            for (int i = 0; i < Courses.Count; i++)
            {

                if (Courses[i].CourseId == course.CourseId) return false;
                
               
                
            }
            Courses.Add(course);
            return true;

        }

        public string PrintDetails()
        {
            string courseName = "";
            if (Courses.Count == 0)
            {
                courseName = "No Courses";
            }
            else
            {
                for (int i = 0; i < Courses.Count; i++)
                {
                    courseName += Courses[i].Title;
                    if(i!= Courses.Count - 1)
                    {
                        courseName+=", ";
                    }


                }
            }
            return "ID: " + StudentId + "\n" + "Name: " + Name + "\n" + "Age: " + Age + "\n" + "Courses: " + courseName;
        }
    }
}
