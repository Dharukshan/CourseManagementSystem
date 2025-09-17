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
using CourseManagementSystem.Helper;


namespace CourseManagementSystem
{
    public partial class StudentsAdd : Form
    {
        public StudentsAdd()
        {
            InitializeComponent();
            LoadStudentData();

            TstudentsView.CellClick += TstudentsView_CellContentClick;
        }

        //Remove Button Click
        private void button2_Click(object sender, EventArgs e) 
        {
            // Check if the Student ID field is empty
            if (string.IsNullOrWhiteSpace(snametxt.Text))
            {
                MessageBox.Show("Please select a student to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string studentID = snametxt.Text;

            // Method to remove the student
            AddStudentsDB addStudentsDB = new AddStudentsDB();
            if (addStudentsDB.RemoveStudent(studentID))
            {
                // Clear the input fields and reload the data
                ClearStudentFields();
                LoadStudentData();
            }
        }

        private void TstudentsView_CellContentClick(object sender, DataGridViewCellEventArgs e)//Datagrid View
        {
            // Checking if a valid row is clicked
            if (e.RowIndex >= 0)
            {
                // Geting the selected row
                DataGridViewRow row = TstudentsView.Rows[e.RowIndex];

                // Filling the text boxes with the selected row's data
                snametxt.Text = row.Cells["Student_ID"].Value.ToString();
                sidtxt.Text = row.Cells["Student_Name"].Value.ToString();
                seTxt.Text = row.Cells["Enrolled_Course"].Value.ToString();
                sNotxt.Text = row.Cells["Phone_Number"].Value.ToString();
            }

        }
        //Add Students button
        private void Studentaddbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(snametxt.Text) ||
               string.IsNullOrWhiteSpace(sidtxt.Text) ||
               string.IsNullOrWhiteSpace(seTxt.Text) ||
               string.IsNullOrWhiteSpace(sNotxt.Text))
              
            {
                MessageBox.Show("Please fill all the relevant fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Method validates input and creates a Student object
            // Association with Student class
            Student newStudent = new Student(
             snametxt.Text,
             sidtxt.Text,
             seTxt.Text,
             sNotxt.Text
         );

            // Association with AddStudentsDB class
            AddStudentsDB addStudentsDB = new AddStudentsDB();
            if (addStudentsDB.AddStudent(newStudent))
            {
                ClearStudentFields();
                LoadStudentData();
            }
        }

        //Loading data to grid
        private void LoadStudentData()
        {
            AddStudentsDB addStudentsDB = new AddStudentsDB();
            DataTable dataTable = addStudentsDB.LoadStudentData();

            if (dataTable != null)
            {
                TstudentsView.DataSource = dataTable;
            }
        }

        private void ClearStudentFields()
        {
            // Method to clear the fields
            AddStudentsDB addStudentsDB = new AddStudentsDB();
            addStudentsDB.ClearStudentFields(snametxt, sidtxt, seTxt, sNotxt);
        }

        //Update Button Click
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(snametxt.Text) ||
               string.IsNullOrWhiteSpace(sidtxt.Text) ||
               string.IsNullOrWhiteSpace(seTxt.Text) ||
               string.IsNullOrWhiteSpace(sNotxt.Text))

            {
                MessageBox.Show("Please fill all the relevant fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Student updatedStudent = new Student(
                snametxt.Text,
                sidtxt.Text,
                seTxt.Text,
                sNotxt.Text
            );

            // Useing the DbAddCourses class to update the course
            AddStudentsDB addStudentsDB = new AddStudentsDB();
            if (addStudentsDB.UpdateStudent(updatedStudent))
            {
                // Clearing the fields and reload the data
                ClearStudentFields();
                LoadStudentData();
            };

               
           
        }

        private void ClearBtn_Click(object sender, EventArgs e)//clear
        {
            ClearStudentFields();

        }

        private void Dashbtn4_Click(object sender, EventArgs e)
        {
            TeacherInterface teacherInterface = new TeacherInterface();
            teacherInterface.Show();
            Hide();
        }

        private void Studentbtn4_Click(object sender, EventArgs e)
        {
            StudentsAdd studentsAdd = new StudentsAdd();
            studentsAdd.Show();
            Hide();
        }

        private void Coursebtn4_Click(object sender, EventArgs e)
        {
            Addcourses addcourses = new Addcourses();
            addcourses.Show();
            Hide();
        }

        private void signoutTeachersStudent_Click(object sender, EventArgs e)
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

        private void Assignmentbtn4_Click(object sender, EventArgs e)
        {
            AssignmentsAdd assignmentsAdd = new AssignmentsAdd();
            assignmentsAdd.Show();
            Hide();
        }

        private void Enrollmentbtn4_Click(object sender, EventArgs e)
        {
            EntrollmentsApproval entrollmentsApproval = new EntrollmentsApproval();
            entrollmentsApproval.Show();
            this.Hide();
        }

        private void SIDtext_Click(object sender, EventArgs e)
        {

        }

        private void ECtext_Click(object sender, EventArgs e)
        {

        }
    }
}
