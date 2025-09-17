using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem
{
    // Instructor inherits from User
    internal class Instructor : User
    {
        public string Modules { get; set; }

        public Instructor(string instructorId, string name, string modules, string phoneNumber)
            // Inheritance implementation
            : base(instructorId, name, phoneNumber)
        {
            Modules = modules;
        }
    }
}
