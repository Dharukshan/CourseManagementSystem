using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem
{
    internal class Submission
    {
        // Encapsulation is implemented using relevant properties
        public string Student_ID { get; set; }
        public string Assignment_Name { get; set; }

        // Constructor to initialize the Submission object
        public Submission(string student_ID, string assignment_Name)
        {
            // Encapsulation through their properties
            Student_ID = student_ID;
            Assignment_Name = assignment_Name;
        }
    }
}
