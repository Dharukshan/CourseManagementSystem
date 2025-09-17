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
    public partial class AdminInterface : Form
    {
        public AdminInterface()
        {
            InitializeComponent();
        }

        private void DashAdminbtn_Click(object sender, EventArgs e)
        {
            AdminInterface adminInterface = new AdminInterface();
            adminInterface.Show();
            this.Hide();
        }

        private void InstructorBtn_Click(object sender, EventArgs e)
        {
            InstructorAdd instructorAdd = new InstructorAdd(); 
            instructorAdd.Show();
            this.Hide();
        }

        private void signoutAdmin_Click(object sender, EventArgs e)
        {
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
