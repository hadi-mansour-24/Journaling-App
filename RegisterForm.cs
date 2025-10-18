using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace JournalingApp
{
    public partial class RegisterForm : Form
    {
        // Connection string to database
        string connectionString = @"Data Source=DESKTOP-LF8T2SB\SQLEXPRESS;Initial Catalog=JournalingAppDB;Integrated Security=True;";

        public RegisterForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized; // Maximize window on open
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Get username and password entered by the user
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Check if any of the fields is empty
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("All fields are required");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Open connection to database
                    conn.Open();

                    // Check if username already exists (case insensitive)
                    string checkUserQuery = $"SELECT COUNT(*) FROM Users WHERE LOWER(Username) = '{username.ToLower()}'";
                    using (SqlCommand checkCmd = new SqlCommand(checkUserQuery, conn))
                    {
                        int userCount = (int)checkCmd.ExecuteScalar(); // Get the number of matching users

                        if (userCount > 0)
                        {
                            MessageBox.Show("Username already exists");
                            return; // Stop registration if username exists
                        }
                    }

                    // Insert new user into database
                    string insertQuery = $"INSERT INTO Users (Username, Password) VALUES ('{username}', '{password}')";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        int rowsAffected = insertCmd.ExecuteNonQuery(); // Execute insert command

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Registration successful!");
                            ClearInputs(); // Clear input fields after successful registration
                        }
                        else
                        {
                            MessageBox.Show("Registration failed. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message);
            }
        }



        private void ClearInputs()
        {
            // Clear the username and password textboxes
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        { 

        }
    }
}
