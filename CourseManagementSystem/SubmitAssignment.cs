using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using CourseManagementSystem.Helper;

namespace CourseManagementSystem
{
    public partial class SubmitAssignment : Form
    {
        public SubmitAssignment()
        {
            InitializeComponent();
            SubmissionData();
        }

        private void AddFileTN_Click(object sender, EventArgs e)
        {
            
        }

        private void StudentsSubmitAssignmentbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(submittingStudentAssignment.Text) ||
               string.IsNullOrWhiteSpace(submittingAssignment.Text))

            {
                MessageBox.Show("Please fill all the relevant fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Method validates input and creates a Submission object
            // Association with Submission class
            Submission newSubmission = new Submission(
                submittingStudentAssignment.Text,
                submittingAssignment.Text
            );

            // Association with SubmitAssignmentDb class
            SubmitAssignmentDb submitAssignmentDb = new SubmitAssignmentDb();
            if (submitAssignmentDb.AddSubmission(newSubmission))
            {
                ClearSubmissionFields();
                SubmissionData();
            }
        }

        private void SubmissionData()
        {
            // Association with SubmitAssignmentDb class
            SubmitAssignmentDb submitAssignmentDb = new SubmitAssignmentDb();
            DataTable dataTable = submitAssignmentDb.SubmissionData();

            if (dataTable != null)
            {
                SSubmitAssignmentView.DataSource = dataTable;
            }
        }

        private void ClearSubmissionFields()
        {
            // Method to clear the fields
            SubmitAssignmentDb submitAssignmentDb = new SubmitAssignmentDb();
            submitAssignmentDb.ClearSubmissionFields(submittingStudentAssignment, submittingAssignment);
        }

        private void ClearSubmitAssignmentBtn_Click(object sender, EventArgs e)
        {
            // Clear input fields
            ClearSubmissionFields();


            // Refresh the DataGridView
            SubmissionData();
        }

        private void DashSubmitAssignmentbtn4_Click(object sender, EventArgs e)
        {
            StudentInterface studentInterface = new StudentInterface();
            studentInterface.Show();
            this.Hide();
        }

        private void SSubmitAssignmentbtn4_Click(object sender, EventArgs e)
        {
            ViewStudents viewStudents = new ViewStudents();
            viewStudents.Show();
            this.Hide();
        }

        private void CSubmitAssignmentbtn4_Click(object sender, EventArgs e)
        {
            ViewCourses viewCourses = new ViewCourses();
            viewCourses.Show();
            this.Hide();
        }

        private void ASubmitAssignmentbtn4_Click(object sender, EventArgs e)
        {
            SubmitAssignment submitAssignment = new SubmitAssignment();
            submitAssignment.Show();
            this.Hide();
        }

        private void EnrollmentSubmitAssignmentbtn4_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Hide();
        }

        private void signoutSubmitAssignment_Click(object sender, EventArgs e)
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
    }
}
