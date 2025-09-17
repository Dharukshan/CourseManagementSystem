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
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void AdminloginBTN_Click(object sender, EventArgs e)
        {
            LoginDb adminLoginDb = new LoginDb();

            // Check if username and password match database records
            bool isValid = adminLoginDb.AdminLogVerification(AdminUsername.Text, AdminPasswd.Text);

            if (isValid)
            {
                // Display success message when the admin logged accurately
                MessageBox.Show("Login Successful!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //Displaying Instructor Dashboard
                AdminInterface adminInterface = new AdminInterface();
                adminInterface.Show();
                this.Hide();
            }
            else
            {
                // Clear input fields when the verification is invalid
                MessageBox.Show("Invalid Login. Please check your username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AdminUsername.Clear();
                AdminPasswd.Clear();
                AdminUsername.Focus();
            }
        }

        private void AdminBackBtn_Click(object sender, EventArgs e)
        {
            CourseManagementStart courseManagementStart = new CourseManagementStart();
            courseManagementStart.Show();
            this.Hide();
        }

        private void AdminshowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Shows the actual password when box is checked, hides it with * when unchecked
            AdminPasswd.PasswordChar = AdminshowPassword.Checked ? '\0' : '*';
        }
    }
}
