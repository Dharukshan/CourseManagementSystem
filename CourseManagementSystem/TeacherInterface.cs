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
    public partial class TeacherInterface : Form
    {
        public TeacherInterface()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void TeacherInterface_Load(object sender, EventArgs e)
        {

        }

        private void signout_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to Logout?"
                ,"Confirmation message",MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Hide();
            }
        }

        private void Dashbtn1_Click(object sender, EventArgs e)
        {
            TeacherInterface teacherInterface = new TeacherInterface();
            teacherInterface.Show();
            Hide();
        }

        private void Coursebtn1_Click(object sender, EventArgs e)
        {
            Addcourses addcourses = new Addcourses();
            addcourses.Show();
            Hide();
        }

        private void sidePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Enrollmentbtn1_Click(object sender, EventArgs e)
        {
            EntrollmentsApproval entrollmentsApproval = new EntrollmentsApproval();
            entrollmentsApproval.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StudentsAdd studentsAdd = new StudentsAdd();
            studentsAdd.Show();
            Hide();
        }

        private void Assignmentbtn1_Click(object sender, EventArgs e)
        {
            AssignmentsAdd assignmentsAdd = new AssignmentsAdd();
            assignmentsAdd.Show();
            Hide();
        }
    }
}
