using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem
{
    // Parent Class
    internal class User
    {
        public string User_ID { get; set; }
        public string Name { get; set; }
        public string Phone_Number { get; set; }

        // Base constructor
        public User(string userId, string name, string phoneNumber)
        {
            User_ID = userId;
            Name = name;
            Phone_Number = phoneNumber;
        }
    }
}
