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
    public partial class CourseManagementStart : Form
    {
        public CourseManagementStart()
        {
            InitializeComponent();
        }

        private void CourseManagementStart_Load(object sender, EventArgs e)
        {

        }

        private void InstructorDirects_Click(object sender, EventArgs e)
        {
            Form1 InstructorLogin = new Form1();
            InstructorLogin.Show();
            this.Hide();
        }

        private void StudentDirects_Click(object sender, EventArgs e)
        {
            StudentLogin studentLogin = new StudentLogin();
            studentLogin.Show();
            this.Hide();
        }

        private void AdminBtn_Click(object sender, EventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();
            adminLogin.Show();
            this.Hide();
        }
    }
}
