using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using CourseManagementSystem.Helper;

namespace CourseManagementSystem
{
    public partial class AssignmentsAdd : Form
    {
        public AssignmentsAdd()
        {
            InitializeComponent();
            LoadAssignmentsData();

            assignmentsgrid.CellContentClick += assignmentsgrid_CellContentClick;
        }

        private void assignmentsgrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Checking if a valid row is clicked
            if (e.RowIndex >= 0)
            {
                // Getting the selected row
                DataGridViewRow row = assignmentsgrid.Rows[e.RowIndex];

                // Filling the textboxes with the selected row's data
                Assignemnt_ID.Text = row.Cells["Assignemnt_ID"].Value.ToString();
                AddAssignemntTitle.Text = row.Cells["Title"].Value.ToString();
                AddAssignemntDescription.Text = row.Cells["Description"].Value.ToString();

                if (row.Cells["Hand_Out_Date"].Value != null)
                    AssignmentHandOutDate.Text = Convert.ToDateTime(row.Cells["Hand_Out_Date"].Value).ToString("yyyy-MM-dd");

                if (row.Cells["Due_Date"].Value != null)
                    AssignmentDueDate.Text = Convert.ToDateTime(row.Cells["Due_Date"].Value).ToString("yyyy-MM-dd");
            }
        }

        private void addABTN_Click(object sender, EventArgs e)
        {
            // Check if any field is empty
            if (string.IsNullOrWhiteSpace(Assignemnt_ID.Text) ||
                string.IsNullOrWhiteSpace(AddAssignemntTitle.Text) ||
                string.IsNullOrWhiteSpace(AddAssignemntDescription.Text) ||
                AssignmentHandOutDate.Value == null ||
                AssignmentDueDate.Value == null)
            {
                MessageBox.Show("Please fill all the relevant fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Create a new Assignment object from the input fields
            // Association with Assignment class
            Assignments newAssignment = new Assignments(
                Assignemnt_ID.Text.Trim(),
                AddAssignemntTitle.Text.Trim(),
                AddAssignemntDescription.Text.Trim(),
                AssignmentHandOutDate.Value,
                AssignmentDueDate.Value
            );

            // Using AddAssignmentsDb class to add the new assignment
            // Association with AddAssignmentsDb class
            AddAssignmentsDb dbHelper = new AddAssignmentsDb();
            if (dbHelper.AddAssignment(newAssignment))
            {
                // Clear the fields 
                ClearFields();

                // Refresh the grid with updated data
                LoadAssignmentsData();
            }
        }

        private void updateABTN_Click(object sender, EventArgs e)
        {
            // Check if any field is empty
            if (string.IsNullOrWhiteSpace(Assignemnt_ID.Text) ||
                string.IsNullOrWhiteSpace(AddAssignemntTitle.Text) ||
                string.IsNullOrWhiteSpace(AddAssignemntDescription.Text) ||
                AssignmentHandOutDate.Value == null ||
                AssignmentDueDate.Value == null)
            {
                MessageBox.Show("Please fill all the relevant fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Create a new Assignments object with the updated details
            Assignments updatedAssignment = new Assignments(
                Assignemnt_ID.Text.Trim(),
                AddAssignemntTitle.Text.Trim(),
                AddAssignemntDescription.Text.Trim(),
                AssignmentHandOutDate.Value,
                AssignmentDueDate.Value
            );

            // Using AddAssignmentsDb class to update the assignment
            AddAssignmentsDb dbHelper = new AddAssignmentsDb();
            if (dbHelper.UpdateAssignment(updatedAssignment))
            {
                // Clear the fields
                ClearFields();

                // Refresh the grid with updated data
                LoadAssignmentsData();
            }

        }

        private void removeABTN_Click(object sender, EventArgs e)
        {
            // Check if Assignment ID is provided
            if (string.IsNullOrWhiteSpace(Assignemnt_ID.Text))
            {
                MessageBox.Show("Please select an assignment to remove.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string assignmentId = Assignemnt_ID.Text.Trim();

            // Using AddAssignmentsDb class to delete the assignment
            AddAssignmentsDb dbHelper = new AddAssignmentsDb();
            if (dbHelper.DeleteAssignment(assignmentId))
            {
                // Clear the fields
                ClearFields();

                // Refresh the grid with updated data
                LoadAssignmentsData();
            }
        }

        private void LoadAssignmentsData()
        {
            AddAssignmentsDb dbHelper = new AddAssignmentsDb();
            DataTable dataTable = dbHelper.LoadAssignmentsData();

            if (dataTable != null)
            {
                assignmentsgrid.DataSource = dataTable;
            }
        }

        private void ClearFields()
        {
            // Method to clear the fields
            AddAssignmentsDb dbHelper = new AddAssignmentsDb();
            dbHelper.ClearFields(Assignemnt_ID, AddAssignemntTitle, AddAssignemntDescription, AssignmentHandOutDate, AssignmentDueDate);
        }

        private void clearcABTN_Click(object sender, EventArgs e)
        {
            // Clear input fields
            ClearFields();
        }

        private void signoutTeachersAssignments_Click(object sender, EventArgs e)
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

        private void DashsbtnA_Click(object sender, EventArgs e)
        {
            TeacherInterface teacherInterface = new TeacherInterface();
            teacherInterface.Show();
            Hide();
        }

        private void StudentbtnA_Click(object sender, EventArgs e)
        {
            StudentsAdd studentsAdd = new StudentsAdd();
            studentsAdd.Show();
            Hide();
        }

        private void CoursebtnA_Click(object sender, EventArgs e)
        {
            Addcourses addcourses = new Addcourses();
            addcourses.Show();
            Hide();
        }

        private void AssignmentbtnA_Click(object sender, EventArgs e)
        {
            AssignmentsAdd assignmentsAdd = new AssignmentsAdd();
            assignmentsAdd.Show();
            Hide();
        }

        private void Enrollmentbtn3_Click(object sender, EventArgs e)
        {
            EntrollmentsApproval entrollmentsApproval = new EntrollmentsApproval();
            entrollmentsApproval.Show();
            this.Hide();
        }
    }
}
