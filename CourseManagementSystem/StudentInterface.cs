using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseManagementSystem
{
    public partial class StudentInterface : Form
    {
        public StudentInterface()
        {
            InitializeComponent();
        }

        private void DashStudentIbtn1_Click(object sender, EventArgs e)
        {
            StudentInterface studentInterface =  new StudentInterface();
            studentInterface.Show();
            this.Hide();
        }

        private void CourseStudentIbtn1_Click(object sender, EventArgs e)
        {
            ViewCourses viewCourses = new ViewCourses();
            viewCourses.Show();
            this.Hide();
        }

        private void EnrollmentStudentIbtn1_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Hide();
        }

        private void AssignmentStudentIbtn1_Click(object sender, EventArgs e)
        {
            SubmitAssignment submitAssignment = new SubmitAssignment();
            submitAssignment.Show();
            this.Hide();
        }

        private void buttonStudentI2_Click(object sender, EventArgs e)
        {
            ViewStudents viewStudents= new ViewStudents();
            viewStudents.Show();
            this.Hide();
        }

        private void signoutStudentI_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to Logout?"
                , "Confirmation message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                StudentLogin studentLogin = new StudentLogin();
                studentLogin.Show();
                this.Hide();
            }
        }
    }
}
