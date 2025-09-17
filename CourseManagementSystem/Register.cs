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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void topPanel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtNIC.Text) ||
                EnrollDOB.Value == null ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(CMBcourse.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Method validates input and creates a Enrollment object
            // Association with Enrollment class
            Enrollment newEnrollment = new Enrollment(
                txtName.Text,
                txtNIC.Text,
                txtAddress.Text,
                EnrollDOB.Value,
                txtPhone.Text,
                txtEmail.Text,
                CMBcourse.Text
            );

            // Association with StudentsEnrollDb class
            StudentsEnrollDb studentsEnrollDb = new StudentsEnrollDb();
            if (studentsEnrollDb.RegisterStudents(newEnrollment))
            {
                ClearEnrollFields();
            }
        }

        private void ClearEnrollFields()
        {
            // Method to clear the fields
            StudentsEnrollDb studentsEnrollDb = new StudentsEnrollDb();
            studentsEnrollDb.ClearEnrollFields(txtName, txtNIC, EnrollDOB, txtAddress, txtPhone, txtEmail);
        }
       
        private void btnBack_Click(object sender, EventArgs e)
        {
            // Clear input fields
            ClearEnrollFields();
        }

        private void signoutStudentsEnroll_Click(object sender, EventArgs e)
        {
            // User confirmation before logout
            DialogResult check = MessageBox.Show("Are you sure you want to Logout?"
                , "Confirmation message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                StudentLogin studentLogin = new StudentLogin();
                studentLogin.Show();
                this.Hide();
            }
        }

        private void Enrollmentbtn2_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Hide();
        }

        private void Assignmentbtn2_Click(object sender, EventArgs e)
        {
            SubmitAssignment submitAssignment = new SubmitAssignment();
            submitAssignment.Show();
            this.Hide();
        }

        private void Coursebtn2_Click(object sender, EventArgs e)
        {
            ViewCourses viewCourses = new ViewCourses();
            viewCourses.Show();
            this.Hide();
        }

        private void Studentbtn2_Click(object sender, EventArgs e)
        {
            ViewStudents viewStudents = new ViewStudents();
            viewStudents.Show();
            this.Hide();
        }

        private void Dashbtn2_Click(object sender, EventArgs e)
        {
            StudentInterface studentInterface = new StudentInterface();
            studentInterface.Show();
            this.Hide();
        }
    }
}
