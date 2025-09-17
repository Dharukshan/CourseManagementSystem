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
    internal class DbAddCourses
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        // Method to add course
        // Abstraction by hiding implementation details
        public bool Addcourses(Course newCourse)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Insert new course to Database table
                    string query = "INSERT INTO CourseDetails (Course_ID, Course_Name, Description, Modules, Duration) " +
                                   "VALUES (@Course_ID, @Course_Name, @Description, @Modules, @Duration)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Course_ID", newCourse.Course_ID);
                        cmd.Parameters.AddWithValue("@Course_Name", newCourse.Course_Name);
                        cmd.Parameters.AddWithValue("@Description", newCourse.Description);
                        cmd.Parameters.AddWithValue("@Modules", newCourse.Modules);
                        cmd.Parameters.AddWithValue("@Duration", newCourse.Duration);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Course added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Method to update course
        public bool UpdateCourse(Course course)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE CourseDetails SET Course_Name = @Course_Name, Description = @Description, Modules = @Modules, Duration = @Duration WHERE Course_ID = @Course_ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Course_ID", course.Course_ID);
                        cmd.Parameters.AddWithValue("@Course_Name", course.Course_Name);
                        cmd.Parameters.AddWithValue("@Description", course.Description);
                        cmd.Parameters.AddWithValue("@Modules", course.Modules);
                        cmd.Parameters.AddWithValue("@Duration", course.Duration);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Course updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to update course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Method to remove course
        public bool RemoveCourse(string courseID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM CourseDetails WHERE Course_ID = @Course_ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Course_ID", courseID);
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Course removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to remove course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Method to Load Data
        public DataTable LoadCoursesData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM CourseDetails";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        // Create table to store results
                        DataTable dataTable = new DataTable();

                        // Fill table with query results & return the filled table
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Method to clear fields
        public void ClearFields(TextBox AddCourseID, TextBox AddCourseName, TextBox AddCourseDescription, TextBox AddCourseModules)
        {
            AddCourseID.Clear();
            AddCourseName.Clear();
            AddCourseDescription.Clear();
            AddCourseModules.Clear();
        }
    }
}
