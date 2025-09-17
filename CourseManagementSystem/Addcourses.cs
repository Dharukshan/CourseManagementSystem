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
    public partial class Addcourses : Form
    {

        public Addcourses()
        {
            InitializeComponent();
            LoadCoursesData();

            coursesgrid.CellClick += coursesgrid_CellClick;
        }

        private void addCourse_Paint(object sender, PaintEventArgs e)
        {

        }

        private void coursesgrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Checking if a valid row is clicked
            if (e.RowIndex >= 0)
            {
                // Geting the selected row
                DataGridViewRow row = coursesgrid.Rows[e.RowIndex];

                // Filling the text boxes with the selected row's data
                AddCourseID.Text = row.Cells["Course_ID"].Value?.ToString();
                AddCourseName.Text = row.Cells["Course_Name"].Value?.ToString();
                AddCourseDescription.Text = row.Cells["Description"].Value?.ToString();
                AddCourseModules.Text = row.Cells["Modules"].Value?.ToString();
                AddCourseDuration.Text = row.Cells["Duration"].Value?.ToString();
            }
        }

        private void addcBTN_Click(object sender, EventArgs e)
        {
            // Check if any field is empty
            if (string.IsNullOrWhiteSpace(AddCourseID.Text) ||
                string.IsNullOrWhiteSpace(AddCourseName.Text) ||
                string.IsNullOrWhiteSpace(AddCourseDescription.Text) ||
                string.IsNullOrWhiteSpace(AddCourseModules.Text) ||
                string.IsNullOrWhiteSpace(AddCourseDuration.Text))
            {
                MessageBox.Show("Please fill all the fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Method validates input and creates a Course object
            // Association with Course class
            Course newCourse = new Course(
                AddCourseID.Text,
                AddCourseName.Text,
                AddCourseDescription.Text,
                AddCourseModules.Text,
                AddCourseDuration.Text
            );

            // Association with DbAddCourses class
            DbAddCourses dbAddCourses = new DbAddCourses();
            if (dbAddCourses.Addcourses(newCourse))
            {
                ClearFields();
                LoadCoursesData();
            }
        }

        private void updatecBTN_Click(object sender, EventArgs e)
        {
            // Check if any field is empty
            if (string.IsNullOrWhiteSpace(AddCourseID.Text) ||
                string.IsNullOrWhiteSpace(AddCourseName.Text) ||
                string.IsNullOrWhiteSpace(AddCourseDescription.Text) ||
                string.IsNullOrWhiteSpace(AddCourseModules.Text) ||
                string.IsNullOrWhiteSpace(AddCourseDuration.Text))
            {
                MessageBox.Show("Please fill all the fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Association with Course class
            Course updatedCourse = new Course(
                AddCourseID.Text,
                AddCourseName.Text,
                AddCourseDescription.Text,
                AddCourseModules.Text,
                AddCourseDuration.Text
            );

            // Using the DbAddCourses class to update the course
            DbAddCourses dbAddCourses = new DbAddCourses();
            if (dbAddCourses.UpdateCourse(updatedCourse))
            {
                // Clearing the fields and reload the data
                ClearFields();
                LoadCoursesData();
            }
        }

        private void removecBTN_Click(object sender, EventArgs e)
        {
            // Check if the Course ID field is empty
            if (string.IsNullOrWhiteSpace(AddCourseID.Text))
            {
                MessageBox.Show("Please select a course to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string courseID = AddCourseID.Text;

            // Method to remove the course
            DbAddCourses dbAddCourses = new DbAddCourses();
            if (dbAddCourses.RemoveCourse(courseID))
            {
                // Clear the input fields and reload the data
                ClearFields();
                LoadCoursesData();
            }
        }

        private void LoadCoursesData()
        {
            //Method to load the fields
            DbAddCourses dbAddCourses = new DbAddCourses();
            DataTable dataTable = dbAddCourses.LoadCoursesData();

            if (dataTable != null)
            {
                coursesgrid.DataSource = dataTable;
            }
        }

        private void ClearFields()
        {
            // Method to clear the fields
            DbAddCourses dbAddCourses = new DbAddCourses();
            dbAddCourses.ClearFields(AddCourseID, AddCourseName, AddCourseDescription, AddCourseModules);
        }

        private void clearcBTN_Click(object sender, EventArgs e)
        {
            // Clears the input fields
            ClearFields();
        }

        private void signoutTeachersCourses_Click(object sender, EventArgs e)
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

        private void Dashbtn3_Click(object sender, EventArgs e)
        {
            TeacherInterface teacherInterface = new TeacherInterface();
            teacherInterface.Show();
            Hide();
        }

        private void Studentbtn2_Click(object sender, EventArgs e)
        {
            StudentsAdd studentsAdd = new StudentsAdd();
            studentsAdd.Show();
            Hide();
        }

        private void Coursebtn3_Click(object sender, EventArgs e)
        {
            Addcourses addcourses = new Addcourses();
            addcourses.Show();
            Hide();
        }

        private void Assignmentbtn3_Click(object sender, EventArgs e)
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

