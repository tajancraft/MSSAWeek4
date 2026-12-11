using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4._2._1
{
    public class Student
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public double GPA { get; set; }

        public Student(string studentId, string studentName, double gpa)
        {
            StudentId = studentId;
            StudentName = studentName;
            GPA = gpa;
        }

        public override string ToString()
        {
            return $"Student ID: {StudentId}\n Name: {StudentName}\n GPA: {GPA}";
        }
    }
}

    
