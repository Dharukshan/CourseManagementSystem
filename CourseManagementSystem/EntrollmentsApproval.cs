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
    public partial class EntrollmentsApproval : Form
    {
        public EntrollmentsApproval()
        {
            InitializeComponent();
            LoadEnrollData();
            LoadApprovalData();
        }

        private void addEnrolAgree_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadEnrollData()
        {
            StudentsEnrollDb studentsEnrollDb = new StudentsEnrollDb();
            DataTable dataTable = studentsEnrollDb.LoadEnrollData();

            if (dataTable != null)
            {
                EnrolAgreegrid.DataSource = dataTable;
            }
        }

        private void LoadApprovalData()
        {
            StudentsEnrollDb studentsEnrollDb = new StudentsEnrollDb();
            DataTable dataTable = studentsEnrollDb.LoadApprovalData();

            if (dataTable != null)
            {
                ApprovedFinallyGrid.DataSource = dataTable;
            }
        }

        private void addEnrolAgreeBTN_Click(object sender, EventArgs e)
        {
            if (EnrolAgreegrid.SelectedRows.Count > 0)
            {
                try
                {
                    // Get selected row
                    DataGridViewRow selectedRow = EnrolAgreegrid.SelectedRows[0];
                    string enName = selectedRow.Cells["En_Name"].Value.ToString();
                    string enNIC = selectedRow.Cells["En_NIC"].Value.ToString();

                    // Create instance of StudentsEnrollDb
                    StudentsEnrollDb dbHelper = new StudentsEnrollDb();

                    // Approve the student enrollment
                    if (dbHelper.ApproveEnrollment(enName, enNIC))
                    {
                        // Refresh grids
                        LoadEnrollData();
                        LoadApprovalData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a student to approve.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void clearEnrolAgreeABTN_Click(object sender, EventArgs e)
        {
            if (EnrolAgreegrid.SelectedRows.Count > 0)
            {
                try
                {
                    // Get selected row
                    DataGridViewRow selectedRow = EnrolAgreegrid.SelectedRows[0];
                    string enNIC = selectedRow.Cells["En_NIC"].Value.ToString();

                    // Create instance of StudentsEnrollDb
                    StudentsEnrollDb dbHelper = new StudentsEnrollDb();

                    // Remove the student enrollment
                    if (dbHelper.RemoveEnrollment(enNIC))
                    {
                        // Refresh grids
                        LoadEnrollData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a student to decline.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DashsEnrolAgreebtnA_Click(object sender, EventArgs e)
        {
            TeacherInterface teacherInterface = new TeacherInterface();
            teacherInterface.Show();
            Hide();
        }

        private void StudentEnrolAgreebtnA_Click(object sender, EventArgs e)
        {
            StudentsAdd studentsAdd = new StudentsAdd();
            studentsAdd.Show();
            Hide();
        }

        private void CourseEnrolAgreebtnA_Click(object sender, EventArgs e)
        {
            Addcourses addcourses = new Addcourses();
            addcourses.Show();
            Hide();
        }

        private void AssignmentEnrolAgreebtnA_Click(object sender, EventArgs e)
        {
            AssignmentsAdd assignmentsAdd = new AssignmentsAdd();
            assignmentsAdd.Show();
            Hide();
        }

        private void EnrollmentEnrolAgreebtn3_Click(object sender, EventArgs e)
        {
            EntrollmentsApproval entrollmentsApproval = new EntrollmentsApproval();
            entrollmentsApproval.Show();
            this.Hide();
        }

        private void signoutEnrolAgree_Click(object sender, EventArgs e)
        {
            // User confirmation before logout
            DialogResult check = MessageBox.Show("Are you sure you want to Logout?"
                , "Confirmation message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Hide();
            }
        }
    }
}
