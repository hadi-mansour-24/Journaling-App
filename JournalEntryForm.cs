using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace JournalingApp
{
    public partial class JournalEntryForm : Form
    {
        // Connection string to SQL Server 
        string connectionString = @"Data Source=DESKTOP-LF8T2SB\SQLEXPRESS;Initial Catalog=JournalingAppDB;Integrated Security=True;";

        public int LoggedInUserID { get; set; } = -1;

        // -1 means new entry; any other value means we are editing existing entry
        public int EditingEntryID = -1;

        public JournalEntryForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void JournalEntryForm_Load(object sender, EventArgs e)
        {
            // Clear existing items in mood combo box if there any
            cmbMood.Items.Clear();

            // Add moods to the combo box
            cmbMood.Items.Add("Happy");
            cmbMood.Items.Add("Sad");
            cmbMood.Items.Add("Excited");
            cmbMood.Items.Add("Neutral");
            cmbMood.Items.Add("Anxious");
            cmbMood.Items.Add("Calm");
            cmbMood.Items.Add("Angry");
            cmbMood.Items.Add("Tired");
            cmbMood.Items.Add("Hopeful");
            cmbMood.Items.Add("Bored");

            // Set default mood selection to "Neutral"
            cmbMood.SelectedIndex = 3;

            // If editing an existing journal entry (EditingEntryID != -1)
            if (EditingEntryID != -1)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = $"SELECT EntryDate, Title, Mood, Content FROM JournalEntries WHERE EntryID = {EditingEntryID}";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            conn.Open();

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Load entry data into form controls
                                    dtpEntryDate.Value = Convert.ToDateTime(reader["EntryDate"]);
                                    txtTitle.Text = reader["Title"].ToString();
                                    string mood = reader["Mood"].ToString();

                                    // If mood exists in combo box, select it; otherwise select Neutral
                                    if (cmbMood.Items.Contains(mood))
                                        cmbMood.SelectedItem = mood;
                                    else
                                        cmbMood.SelectedIndex = 3; // Neutral
                                    txtContent.Text = reader["Content"].ToString();
                                }
                                else
                                {
                                    MessageBox.Show("Entry not found.");
                                    this.Close();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading entry: " + ex.Message);
                    this.Close();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate that title and content 
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Please fill in the title and content.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (EditingEntryID == -1)  // Insert new entry
                    {
                        string insertQuery = "INSERT INTO JournalEntries (UserID, EntryDate, Title, Mood, Content) VALUES (" +
                            $"{LoggedInUserID}, " +
                            $"'{dtpEntryDate.Value.Date.ToString("yyyy-MM-dd")}', " +
                            $"'{txtTitle.Text.Trim()}', " +
                            $"'{cmbMood.SelectedItem?.ToString() ?? "Neutral"}', " +
                            $"'{txtContent.Text.Trim()}')";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Journal entry saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else  // Update existing entry
                    {
                        string updateQuery = "UPDATE JournalEntries SET " +
                            $"EntryDate = '{dtpEntryDate.Value.Date.ToString("yyyy-MM-dd")}', " +
                            $"Title = '{txtTitle.Text.Trim()}', " +
                            $"Mood = '{cmbMood.SelectedItem?.ToString() ?? "Neutral"}', " +
                            $"Content = '{txtContent.Text.Trim()}' " +
                            $"WHERE EntryID = {EditingEntryID}";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                MessageBox.Show("Update failed: Entry not found.");
                                return;
                            }
                        }

                        MessageBox.Show("Journal entry updated successfully!");
                    }
                }

                // Clear the form fields after save or update
                txtTitle.Clear();
                txtContent.Clear();
                cmbMood.SelectedIndex = -1; // No mood selected

                // Reset editing mode to 'new entry'
                EditingEntryID = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving entry: " + ex.Message);
            }
        }
    }
}
