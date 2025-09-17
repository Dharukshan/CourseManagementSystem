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
    internal class AddAssignmentsDb
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
        private string _connectionString;

        // Method to add an assignment to the database
        // Abstraction by hiding implementation details
        public bool AddAssignment(Assignments newAssignment)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to insert the new assignment
                    string query = "INSERT INTO AssignmentsInformation (Assignemnt_ID, Title, Description, Hand_Out_Date, Due_Date) " +
                                   "VALUES (@Assignemnt_ID, @Title, @Description, @Hand_Out_Date, @Due_Date)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Assignemnt_ID", newAssignment.Assignemnt_ID);
                        cmd.Parameters.AddWithValue("@Title", newAssignment.Title);
                        cmd.Parameters.AddWithValue("@Description", newAssignment.Description);
                        cmd.Parameters.AddWithValue("@Hand_Out_Date", newAssignment.Hand_Out_Date.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@Due_Date", newAssignment.Due_Date.ToString("yyyy-MM-dd HH:mm:ss"));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Assignment added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Method to update an assignment in the database
        public bool UpdateAssignment(Assignments updatedAssignment)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to update the existing assignment
                    string query = "UPDATE AssignmentsInformation SET Title = @Title, Description = @Description, Hand_Out_Date = @Hand_Out_Date, Due_Date = @Due_Date WHERE Assignemnt_ID = @Assignemnt_ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Assignemnt_ID", updatedAssignment.Assignemnt_ID);
                        cmd.Parameters.AddWithValue("@Title", updatedAssignment.Title);
                        cmd.Parameters.AddWithValue("@Description", updatedAssignment.Description);
                        cmd.Parameters.AddWithValue("@Hand_Out_Date", updatedAssignment.Hand_Out_Date.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@Due_Date", updatedAssignment.Due_Date.ToString("yyyy-MM-dd HH:mm:ss"));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Assignment updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Method to delete an assignment from the database
        public bool DeleteAssignment(string assignmentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to delete an assignment by its ID
                    string query = "DELETE FROM AssignmentsInformation WHERE Assignemnt_ID = @Assignemnt_ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Assignemnt_ID", assignmentId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Assignment removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Method to Load Data
        public DataTable LoadAssignmentsData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM AssignmentsInformation";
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

        public void ClearFields(TextBox Assignemnt_ID, TextBox AddAssignemntTitle, TextBox AddAssignemntDescription, DateTimePicker AssignmentHandOutDate, DateTimePicker AssignmentDueDate)
        {
            // Clear TextBox controls
            Assignemnt_ID.Clear();
            AddAssignemntTitle.Clear();
            AddAssignemntDescription.Clear();

            // Reset DateTimePicker controls to the current date
            AssignmentHandOutDate.Value = DateTime.Now;
            AssignmentDueDate.Value = DateTime.Now;
        }
    }
}
