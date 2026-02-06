using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace StudentManagementSystemOOP
{
    internal class Course
    {
        public int CourseId {  get; set; }
        public string Title { get; set; }

        public Instructor Instructor { get; set; }

        public Course(string title,int id,Instructor instructor) 
        {
            CourseId = id;
            Title = title;
            Instructor = instructor;
        }
        public string PrintDetails()
        {
            return "ID: " + CourseId + "\n" + "Title: " + Title + "\n" + "Instructor: " + Instructor.Name;
        }
    }
}
