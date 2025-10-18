using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace JournalingApp
{
    public partial class LoginForm : Form
    {
        // Connection string to connect to the database
        string connectionString = @"Data Source=DESKTOP-LF8T2SB\SQLEXPRESS;Initial Catalog=JournalingAppDB;Integrated Security=True;";

        public LoginForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Get username and password from text boxes
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Check if user entered all fields
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password");
                return;
            }

            try
            {
                // Create a connection to database
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // SQL query to find user with matching username and password
                    string query = $"SELECT * FROM Users WHERE LOWER(Username) = '{username.ToLower()}' AND Password = '{password}'";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Open the database connection
                        conn.Open();

                        // Execute the command and get the result 
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // If a matching user is found
                            {
                                int userId = Convert.ToInt32(reader["UserID"]); // Get the UserID
                                string name = reader["Username"].ToString();   // Get the Username

                                MessageBox.Show("Login Successful!");

                                // Pass username and userId back to the landing form (the main form) to update menu items
                                ((landingForm)this.Owner).SetLogin(name, userId);

                                this.Close(); 
                            }
                            else
                            {
                                // No matching user found
                                MessageBox.Show("Invalid Username or Password");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during login: " + ex.Message);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}
