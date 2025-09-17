using CourseManagementSystem.Helper;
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
    public partial class ViewStudents : Form
    {
        public ViewStudents()
        {
            InitializeComponent();
            LoadStudentData();
        }

        private void LoadStudentData()
        {
            AddStudentsDB addStudentsDB = new AddStudentsDB();
            DataTable dataTable = addStudentsDB.LoadStudentData();

            if (dataTable != null)
            {
                SViewStudents.DataSource = dataTable;
            }
        }

        private void EnrollmentViewStudentsbtn4_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Hide();
        }

        private void DashViewStudentsbtn4_Click(object sender, EventArgs e)
        {
            StudentInterface studentInterface = new StudentInterface();
            studentInterface.Show();
            this.Hide();
        }

        private void StudentViewStudentsbtn4_Click(object sender, EventArgs e)
        {
            ViewStudents viewStudents = new ViewStudents();
            viewStudents.Show();
            this.Hide();
        }

        private void CourseViewStudentsbtn4_Click(object sender, EventArgs e)
        {
            ViewCourses viewCourses = new ViewCourses();
            viewCourses.Show();
            this.Hide();
        }

        private void AssignmentViewStudentsbtn4_Click(object sender, EventArgs e)
        {
            SubmitAssignment submitAssignment = new SubmitAssignment();
            submitAssignment.Show();
            this.Hide();
        }

        private void signoutStudentViewStudents_Click(object sender, EventArgs e)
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
