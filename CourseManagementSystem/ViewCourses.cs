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
    public partial class ViewCourses : Form
    {
        public ViewCourses()
        {
            InitializeComponent();
            LoadCoursesData();
        }

        private void LoadCoursesData()
        {
            DbAddCourses dbAddCourses = new DbAddCourses();
            DataTable dataTable = dbAddCourses.LoadCoursesData();

            if (dataTable != null)
            {
                SViewStudents.DataSource = dataTable;
            }
        }

        private void DashViewCoursebtn_Click(object sender, EventArgs e)
        {
            StudentInterface studentInterface = new StudentInterface();
            studentInterface.Show();
            this.Hide();
        }

        private void StudentViewCoursebtn4_Click(object sender, EventArgs e)
        {
            ViewStudents viewStudents = new ViewStudents();
            viewStudents.Show();
            this.Hide();
        }

        private void CourseViewCoursebtn4_Click(object sender, EventArgs e)
        {
            ViewCourses viewCourses = new ViewCourses();
            viewCourses.Show();
            this.Hide();
        }

        private void AssignmentViewCoursebtn4_Click(object sender, EventArgs e)
        {
            SubmitAssignment submitAssignment = new SubmitAssignment();
            submitAssignment.Show();
            this.Hide();
        }

        private void EnrollmentViewCoursebtn4_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Hide();
        }

        private void signoutCourseViewStudents_Click(object sender, EventArgs e)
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
