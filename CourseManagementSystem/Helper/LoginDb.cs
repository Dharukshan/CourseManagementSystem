using Microsoft.IdentityModel.Protocols;
using NLog.Internal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseManagementSystem.Helper
{
    internal class LoginDb
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        //Dbhelper for the Admin Username & Password Verification
        public bool AdminLogVerification(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // SQL query to count matching admin records
                string query = "SELECT COUNT(*) FROM AdminLoginData WHERE UserID=@UserID AND Password=@Password";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    // Return true if match found, false if not
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        //Dbhelper for the Teacher Username & Password Verification
        public bool TeacherLogVerification(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(connectionString)) 
            {
                con.Open();

                // SQL query to count matching Teacher records
                string query = "SELECT COUNT(*) FROM InstructorLoginData WHERE UserID=@UserID AND Password=@Password";

                using (SqlCommand cmd = new SqlCommand(query, con)) 
                {
                    cmd.Parameters.AddWithValue("@UserID", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    // Return true if match found, false if not
                    int count = (int)cmd.ExecuteScalar(); 
                    return count > 0; 
                }
            }
        }

        //Dbhelper for the Students Username & Password Verification
        public bool StudentLogVerification(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(connectionString)) 
            {
                con.Open();

                // SQL query to count matching Students records
                string query = "SELECT COUNT(*) FROM StudentLoginInformation WHERE StudentLoginUsername=@StudentLoginUsername AND StudentLoginPasswd=@StudentLoginPasswd";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentLoginUsername", username);
                    cmd.Parameters.AddWithValue("@StudentLoginPasswd", password);

                    // Return true if match found, false if not
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}
