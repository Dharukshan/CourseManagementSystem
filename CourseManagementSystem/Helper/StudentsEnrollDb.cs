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
using System.Xml.Linq;

namespace CourseManagementSystem.Helper
{
    internal class StudentsEnrollDb
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        // Method to Register student
        // Abstraction by hiding implementation details
        public bool RegisterStudents(Enrollment newEnrollment)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    //  Register new student to Database table
                    string query = "INSERT INTO EnrollmentDetails (En_Name, En_NIC, En_Address, En_DOB, En_Phone, En_Email, En_SCourse) " +
                                   "VALUES (@En_Name, @En_NIC, @En_Address, @En_DOB, @En_Phone, @En_Email, @En_SCourse)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@En_Name", newEnrollment.En_Name);
                        cmd.Parameters.AddWithValue("@En_NIC", newEnrollment.En_NIC);
                        cmd.Parameters.AddWithValue("@En_Address", newEnrollment.En_Address);
                        cmd.Parameters.AddWithValue("@En_DOB", newEnrollment.En_DOB);
                        cmd.Parameters.AddWithValue("@En_Phone", newEnrollment.En_Phone);
                        cmd.Parameters.AddWithValue("@En_Email", newEnrollment.En_Email);
                        cmd.Parameters.AddWithValue("@En_SCourse", newEnrollment.En_SCourse);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Your information saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        public DataTable LoadEnrollData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM EnrollmentDetails";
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

        // Method to Load Approval Data
        public DataTable LoadApprovalData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM ApprovedEnrollments";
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

        // Method to Approve Student Enrollment
        public bool ApproveEnrollment(string enName, string enNIC)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Start transaction to ensure both operations complete
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Insert into ApprovedEnrollments table
                        string insertQuery = "INSERT INTO ApprovedEnrollments (En_Name, En_NIC) VALUES (@En_Name, @En_NIC)";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            insertCmd.Parameters.AddWithValue("@En_Name", enName);
                            insertCmd.Parameters.AddWithValue("@En_NIC", enNIC);
                            insertCmd.ExecuteNonQuery();
                        }

                        // Delete from EnrollmentDetails table
                        string deleteQuery = "DELETE FROM EnrollmentDetails WHERE En_NIC = @En_NIC";
                        using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@En_NIC", enNIC);
                            deleteCmd.ExecuteNonQuery();
                        }

                        // Complete transaction
                        transaction.Commit();
                        MessageBox.Show("Student enrollment approved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                    catch
                    {
                        // Undo all changes if any operation fails
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Method to Remove a Student Enrollment
        public bool RemoveEnrollment(string enNIC)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM EnrollmentDetails WHERE En_NIC = @En_NIC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@En_NIC", enNIC);
                        conn.Open();

                        // Execute delete and check if successful
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student enrollment removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to remove student enrollment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Method to clear fields
        public void ClearEnrollFields(TextBox txtName, TextBox txtNIC, DateTimePicker EnrollDOB, TextBox txtAddress, TextBox txtPhone, TextBox txtEmail)
        {
            txtName.Clear();
            txtNIC.Clear();
            EnrollDOB.Value = DateTime.Now;
            txtAddress.Clear();       
            txtPhone.Clear();
            txtEmail.Clear();
        }
    }
}
