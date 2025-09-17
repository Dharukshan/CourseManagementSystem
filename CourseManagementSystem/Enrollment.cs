using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem
{
    internal class Enrollment
    {
        // Encapsulation is implemented using relevant properties
        public string En_Name {  get; set; }
        public string En_NIC { get; set; }
        public string En_Address { get; set; }
        public DateTime En_DOB { get; set; }
        public string En_Phone { get; set; }
        public string En_Email { get; set; }
        public string En_SCourse { get; set; }

        // Constructor to initialize the Enrollment object
        public Enrollment(string en_Name, string en_NIC, string en_Address, DateTime en_DOB, string en_Phone, string en_Email, string en_SCourse)
        {
            // Encapsulation through their properties
            En_Name = en_Name;
            En_NIC = en_NIC;
            En_Address = en_Address;
            En_DOB = en_DOB;
            En_Phone = en_Phone;
            En_Email = en_Email;
            En_SCourse = en_SCourse;
        }
    }
}
