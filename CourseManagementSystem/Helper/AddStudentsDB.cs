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
    internal class AddStudentsDB
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        // Method to add Students
        // Abstraction by hiding implementation details
        public bool AddStudent(Student newStudent)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Insert new Student to the Database table
                    string query = "INSERT INTO StudentsDetails (Student_ID, Student_Name, Enrolled_Course, Phone_Number) " +
                                      "VALUES (@Student_ID, @Student_Name, @Enrolled_Course, @Phone_Number)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Student_ID", newStudent.User_ID);
                        cmd.Parameters.AddWithValue("@Student_Name", newStudent.Name);
                        cmd.Parameters.AddWithValue("@Enrolled_Course", newStudent.Enrolled_Course);
                        cmd.Parameters.AddWithValue("@Phone_Number", newStudent.Phone_Number);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Method to update Student Info
        public bool UpdateStudent(Student student)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE StudentsDetails SET Student_ID = @Student_ID, Student_Name = @Student_Name, Enrolled_Course = @Enrolled_Course, Phone_Number = @Phone_Number WHERE Student_ID = @Student_ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Student_ID", student.User_ID);
                        cmd.Parameters.AddWithValue("@Student_Name", student.Name);
                        cmd.Parameters.AddWithValue("@Enrolled_Course", student.Enrolled_Course);
                        cmd.Parameters.AddWithValue("@Phone_Number", student.Phone_Number);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student Info updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to update Student info.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // Method to remove Student
        public bool RemoveStudent(string studentID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM StudentsDetails WHERE Student_ID = @Student_ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Student_ID", studentID);
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to remove student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        public DataTable LoadStudentData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM StudentsDetails";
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
        public void ClearStudentFields(TextBox snametxt, TextBox sidtxt, TextBox seTxt, TextBox sNotxt)
        {
            snametxt.Clear();
            sidtxt.Clear();
            seTxt.Clear();
            sNotxt.Clear();
        }
    }


}
