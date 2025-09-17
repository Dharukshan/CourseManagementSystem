using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace CourseManagementSystem
{
    public class Course
    {
        // Encapsulation is implemented using relevant properties
        public string Course_ID { get; set; }
        public string Course_Name { get; set; }
        public string Description { get; set; }
        public string Modules { get; set; }
        public string Duration { get; set; }

        // Constructor to initialize the Course object
        public Course(string courseID, string courseName, string description, string modules, string duration)
        {
            // Encapsulation through their properties
            Course_ID = courseID;
            Course_Name = courseName;
            Description = description;
            Modules = modules;
            Duration = duration;
        }
    }
}
