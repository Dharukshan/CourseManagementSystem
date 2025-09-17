using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem
{
    internal class Assignments
    {
        // Encapsulation is implemented using relevant properties
        public string Assignemnt_ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Hand_Out_Date { get; set; }
        public DateTime Due_Date { get; set; }

        // Constructor to initialize the assignment object
        public Assignments(string assignemnt_ID, string title, string description, DateTime hand_Out_Date, DateTime due_Date)
        {
            // Encapsulation through their properties
            Assignemnt_ID = assignemnt_ID;
            Title = title;
            Description = description;
            Hand_Out_Date = hand_Out_Date;
            Due_Date = due_Date;
        }
    }
}
