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
    internal class InstructorAddDB
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        // Method to add Instructor
        // Abstraction by hiding implementation details
        public bool AddInstructor(Instructor newInstructor)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Insert new Instructor to the Database table
                    string query = "INSERT INTO InstructorDetails (Instructor_ID, Instructor_Name, Modules, Phone_Number) " +
                                      "VALUES (@Instructor_ID, @Instructor_Name, @Modules, @Phone_Number)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Instructor_ID", newInstructor.User_ID);
                        cmd.Parameters.AddWithValue("@Instructor_Name", newInstructor.Name);
                        cmd.Parameters.AddWithValue("@Modules", newInstructor.Modules);
                        cmd.Parameters.AddWithValue("@Phone_Number", newInstructor.Phone_Number);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Instructor added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Method to update Instructor Info
        public bool UpdateInstructor(Instructor instructor)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE InstructorDetails SET Instructor_ID = @Instructor_ID, Instructor_Name = @Instructor_Name, Modules = @Modules, Phone_Number = @Phone_Number WHERE Instructor_ID = @Instructor_ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Instructor_ID", instructor.User_ID);
                        cmd.Parameters.AddWithValue("@Instructor_Name", instructor.Name);
                        cmd.Parameters.AddWithValue("@Modules", instructor.Modules);
                        cmd.Parameters.AddWithValue("@Phone_Number", instructor.Phone_Number);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Instructor Info updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to update Instructor info.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // Method to remove instructor
        public bool RemoveInstructor(string instructorId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM InstructorDetails WHERE Instructor_ID = @Instructor_ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Instructor_ID", instructorId);
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Instructor removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to remove Instructor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        public DataTable LoadInstructorData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM InstructorDetails";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dataTable = new DataTable();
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
        public void ClearInstructorFields(TextBox AddInstructorID, TextBox AddInstructorName, TextBox AddInstructorModules, TextBox AddInstructorPhoneNo)
        {
            AddInstructorID.Clear();
            AddInstructorName.Clear();
            AddInstructorModules.Clear();
            AddInstructorPhoneNo.Clear();
        }
    }
}
