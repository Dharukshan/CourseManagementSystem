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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using System.Text.RegularExpressions;

namespace CourseManagementSystem
{
    public partial class StudentLogin : Form
    {
        public StudentLogin()
        {
            InitializeComponent();
        }

        private void StudentLoginCancelBtn_Click(object sender, EventArgs e)
        {
            CourseManagementStart courseManagementStart = new CourseManagementStart();
            courseManagementStart.Show();
            this.Hide();
        }

        private void StudentshowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Shows the actual password when box is checked, hides it with * when unchecked
            StudentLoginPasswd.PasswordChar = StudentshowPassword.Checked ? '\0' : '*';
        }

        private void StudentLoginBTN_Click(object sender, EventArgs e)
        {
            LoginDb loginDb = new LoginDb();

            // Check if username and password match database records
            bool isValid = loginDb.StudentLogVerification(StudentLoginUsername.Text, StudentLoginPasswd.Text);

            if (isValid)
            {
                // Display success message when the Student logged accurately
                MessageBox.Show("Login Successful!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //Displaying Student Dashboard
                StudentInterface studentInterface = new StudentInterface();
                studentInterface.Show();
                this.Hide();
            }
            else
            {
                // Clear input fields when the verification is invalid
                MessageBox.Show("Invalid Login. Please check your username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                StudentLoginUsername.Clear();
                StudentLoginPasswd.Clear();

                StudentLoginUsername.Focus();
            }

        }
    }
}

