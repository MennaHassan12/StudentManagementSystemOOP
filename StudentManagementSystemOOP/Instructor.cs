using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementSystemOOP
{
    internal class Instructor
    {
        public int InstructorId {  get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public Instructor(string name,int id,string specialization) 
        {
            Name = name;
            InstructorId = id;
            Specialization = specialization;
        }

        public string PrintDetails()
        {
            return "ID: " + InstructorId + "\n" + "Name: " + Name + "\n" + "Specialization: " + Specialization;
        }

    }
}
