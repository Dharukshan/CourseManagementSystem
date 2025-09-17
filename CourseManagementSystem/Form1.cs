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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using CourseManagementSystem.Helper;

namespace CourseManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Password_Click(object sender, EventArgs e)
        {

        }

        private void loginBTN_Click(object sender, EventArgs e)
        {
            LoginDb loginDb = new LoginDb();

            // Check if username and password match database records
            bool isValid = loginDb.TeacherLogVerification(Username.Text, Passwd.Text);

            if (isValid)
            {
                // Display success message when the Student logged accurately
                MessageBox.Show("Login Successful!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //Displaying Teacher/Intructor Dashboard
                TeacherInterface teacherInterface = new TeacherInterface();
                teacherInterface.Show();
                this.Hide();
            }
            else
            {
                //Displaying a error message if the username and passwords doesn't match
                MessageBox.Show("Invalid Login. Please check your username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Username.Clear();
                Passwd.Clear();

                Username.Focus();
            }
        }

        private void Passed_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CourseManagementStart courseManagementStart = new CourseManagementStart();
            courseManagementStart.Show();
            this.Hide(); 
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Shows the actual password when box is checked, hides it with * when unchecked
            Passwd.PasswordChar = showPassword.Checked ? '\0' : '*';
        }
    }
}
