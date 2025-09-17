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
    internal class SubmitAssignmentDb
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        // Method to add Submission
        // Abstraction by hiding implementation details
        public bool AddSubmission(Submission newSubmission)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Insert new submission to Database table
                    string query = "INSERT INTO SubmitAssignment (Student_ID, Assignment_Name) " +
                                    "VALUES (@Student_ID, @Assignment_Name)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Student_ID", newSubmission.Student_ID);
                        cmd.Parameters.AddWithValue("@Assignment_Name", newSubmission.Assignment_Name);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Submisson added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        public DataTable SubmissionData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM SubmitAssignment";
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
        public void ClearSubmissionFields(TextBox submittingStudentAssignment, TextBox submittingAssignment)
        {
            submittingStudentAssignment.Clear();
            submittingAssignment.Clear();
        }
    }
}
