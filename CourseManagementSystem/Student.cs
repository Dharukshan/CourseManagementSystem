using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem
{
    // Student inherits from User
    internal class Student : User
    {
        public string Enrolled_Course { get; set; }

        public Student(string studentId, string name, string enrolledCourse, string phoneNumber)
            // Inheritance implementation
            : base(studentId, name, phoneNumber)
        {
            Enrolled_Course = enrolledCourse;
        }
    }
}
