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
    public partial class InstructorAdd : Form
    {
        public InstructorAdd()
        {
            InitializeComponent();
            LoadInstructorData();

            AddInstructorsgrid.CellClick += AddInstructorsgrid_CellContentClick;
        }

        private void addInsBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AddInstructorID.Text) ||
              string.IsNullOrWhiteSpace(AddInstructorName.Text) ||
              string.IsNullOrWhiteSpace(AddInstructorModules.Text) ||
              string.IsNullOrWhiteSpace(AddInstructorPhoneNo.Text))

            {
                MessageBox.Show("Please fill all the relevant fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Method validates input and creates a Instructor object
            // Association with Instructor class
            Instructor newInstructor = new Instructor(
             AddInstructorID.Text,
             AddInstructorName.Text,
             AddInstructorModules.Text,
             AddInstructorPhoneNo.Text
         );

            // Association with instructorAddDB class
            InstructorAddDB instructorAddDB = new InstructorAddDB();
            if (instructorAddDB.AddInstructor(newInstructor))
            {
                ClearInstructorFields();
                LoadInstructorData();
            }
        }

        //Loading data to grid
        private void LoadInstructorData()
        {
            InstructorAddDB instructorAddDB = new InstructorAddDB();
            DataTable dataTable = instructorAddDB.LoadInstructorData();

            if (dataTable != null)
            {
                AddInstructorsgrid.DataSource = dataTable;
            }
        }

        private void ClearInstructorFields()
        {
            // Method to clear the fields
            InstructorAddDB instructorAddDB = new InstructorAddDB();
            instructorAddDB.ClearInstructorFields(AddInstructorID, AddInstructorName, AddInstructorModules, AddInstructorPhoneNo);
        }


        //Update button
        private void updateInsBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AddInstructorID.Text) ||
              string.IsNullOrWhiteSpace(AddInstructorName.Text) ||
              string.IsNullOrWhiteSpace(AddInstructorModules.Text) ||
              string.IsNullOrWhiteSpace(AddInstructorPhoneNo.Text))

            {
                MessageBox.Show("Please fill all the relevant fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Instructor updatedInstructor = new Instructor(
                AddInstructorID.Text,
                AddInstructorName.Text,
                AddInstructorModules.Text,
                AddInstructorPhoneNo.Text
            );

            // Useing the DbAddCourses class to update the course
            InstructorAddDB instructorAddDB = new InstructorAddDB();
            if (instructorAddDB.UpdateInstructor(updatedInstructor))
            {
                // Clearing the fields and reload the data
                ClearInstructorFields();
                LoadInstructorData();
            };

        }

        // Remove button
        private void removeInsBTN_Click(object sender, EventArgs e)
        {
            // Check if the Student ID field is empty
            if (string.IsNullOrWhiteSpace(AddInstructorID.Text))
            {
                MessageBox.Show("Please select an Instructor to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string instructorId = AddInstructorID.Text;

            // Method to remove the student
            InstructorAddDB instructorAddDB = new InstructorAddDB();
            if (instructorAddDB.RemoveInstructor(instructorId))
            {
                // Clear the input fields and reload the data
                ClearInstructorFields();
                LoadInstructorData();
            }
        }

        private void AddInstructorsgrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Checking if a valid row is clicked
            if (e.RowIndex >= 0)
            {
                // Geting the selected row
                DataGridViewRow row = AddInstructorsgrid.Rows[e.RowIndex];

                // Filling the text boxes with the selected row's data
                AddInstructorID.Text = row.Cells["Instructor_ID"].Value.ToString();
                AddInstructorName.Text = row.Cells["Instructor_Name"].Value.ToString();
                AddInstructorModules.Text = row.Cells["Modules"].Value.ToString();
                AddInstructorPhoneNo.Text = row.Cells["Phone_Number"].Value.ToString();
            }
        }

        private void clearInsBTN_Click(object sender, EventArgs e)
        {
            ClearInstructorFields();
        }

        private void DashAdminbtnIn_Click(object sender, EventArgs e)
        {
            AdminInterface adminInterface = new AdminInterface();
            adminInterface.Show();
            this.Close();
        }

        private void InstructorBtnIn_Click(object sender, EventArgs e)
        {
            InstructorAdd instructorAdd = new InstructorAdd();
            instructorAdd.Show();
            this.Close();
        }

        private void signoutAdminIn_Click(object sender, EventArgs e)
        {
            // User confirmation before logout
            DialogResult check = MessageBox.Show("Are you sure you want to Logout?"
                , "Confirmation message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                AdminLogin adminLogin = new AdminLogin();
                adminLogin.Show();
                this.Hide();
            }
        }
    }
}
