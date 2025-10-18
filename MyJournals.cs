using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace JournalingApp
{
    public partial class MyJournals : Form
    {
        private int loggedInUserID;  // Stores logged-in user's ID
        int selectedEntryId = -1;    // Currently selected journal entry ID (-1 means none selected)

        // Connection string to connect to SQL Server database
        string connectionString = @"Data Source=DESKTOP-LF8T2SB\SQLEXPRESS;Initial Catalog=JournalingAppDB;Integrated Security=True;";

        // Constructor accepts logged-in user ID to load only their entries
        public MyJournals(int userId)
        {
            InitializeComponent();
            loggedInUserID = userId;
            this.WindowState = FormWindowState.Maximized;

            // Wire up event buttons and other controls (didn't work with double click)
            this.Load += MyJournals_Load;
            dgvEntries.SelectionChanged += dgvEntries_SelectionChanged;
            btnDeleteEntry.Click += btnDelete_Click;
            btnEditEntry.Click += btnEditEntry_Click;
            btnSearch.Click += btnSearch_Click;
            btnViewAll.Click += btnViewAll_Click;
            btnExport.Click += btnExport_Click;
        }

        // Load all journal entries for the logged-in user into the DataGridView
        private void LoadJournalEntries()
        {
            try
            {
                DataTable dt = new DataTable();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Simple query selecting entries for current user, newest first
                    string query = $"SELECT EntryID, EntryDate, Title, Mood, Content FROM JournalEntries WHERE UserID = {loggedInUserID} ORDER BY EntryDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);  // Load database rows into DataTable
                        }
                    }
                }

                dgvEntries.DataSource = dt; // Display data in the grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading entries: " + ex.Message);
            }
        }

        // Search entries based on Title or Date filters
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string filterBy = cmbFilterBy.SelectedItem?.ToString();
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(filterBy) || string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please select a filter and enter a keyword.");
                return;
            }

            try
            {
                string query = $"SELECT EntryID, EntryDate, Title, Mood, Content FROM JournalEntries WHERE UserID = {loggedInUserID} AND ";

                // Build WHERE qurey depending on filter type
                if (filterBy == "Title")
                {
                    query += $"Title LIKE '%{keyword}%'";  // Search title containing keyword
                }
                else if (filterBy == "Date")
                {
                    query += $"CONVERT(varchar, EntryDate, 23) LIKE '%{keyword}%'"; // Search date as string
                }
                else
                {
                    MessageBox.Show("Unknown filter selected.");
                    return;
                }

                DataTable dt = new DataTable();

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No entries found.");
                    dgvEntries.DataSource = null; // Clear grid if no results
                }
                else
                {
                    dgvEntries.DataSource = dt; // Show search results
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching entries: " + ex.Message);
            }
        }

        // Reload and display all entries, clear search filters
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadJournalEntries();
            txtSearch.Clear();
            cmbFilterBy.SelectedIndex = -1;
        }

        // Export selected journal entry as a text file
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvEntries.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an entry to export.");
                return;
            }

            try
            {
                int entryId = Convert.ToInt32(dgvEntries.SelectedRows[0].Cells["EntryID"].Value);

                string title = "";
                string content = "";
                string mood = "";
                DateTime date = DateTime.MinValue;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = $"SELECT Title, Content, Mood, EntryDate FROM JournalEntries WHERE EntryID = {entryId}";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Read entry details from DB
                                title = reader["Title"].ToString();
                                content = reader["Content"].ToString();
                                mood = reader["Mood"].ToString();
                                date = Convert.ToDateTime(reader["EntryDate"]);
                            }
                            else
                            {
                                MessageBox.Show("Entry not found.");
                                return;
                            }
                        }
                    }
                }

                // Prepare the export text
                string exportText = $"Title: {title}\nDate: {date.ToShortDateString()}\nMood: {mood}\n\n{content}";

                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt",
                    FileName = $"{title}.txt"
                };

                // Let user pick save location
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(saveDialog.FileName, exportText);
                    MessageBox.Show("Export successful!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting entry: " + ex.Message);
            }
        }

        // Update selectedEntryId when user changes selection in grid
        private void dgvEntries_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEntries.SelectedRows.Count > 0)
            {
                selectedEntryId = Convert.ToInt32(dgvEntries.SelectedRows[0].Cells["EntryID"].Value);
            }
            else
            {
                selectedEntryId = -1;
            }
        }

        // Delete the selected journal entry after user confirmation
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEntryId == -1)
            {
                MessageBox.Show("Please select an entry to delete.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this entry?", "Delete?", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = $"DELETE FROM JournalEntries WHERE EntryID = {selectedEntryId}";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Entry deleted.");
                            LoadJournalEntries();  // Refresh list
                            selectedEntryId = -1;  // Reset selection
                        }
                        else
                        {
                            MessageBox.Show("Entry not found or could not be deleted.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting entry: " + ex.Message);
            }
        }

        // Open the selected entry in the edit form
        private void btnEditEntry_Click(object sender, EventArgs e)
        {
            if (selectedEntryId == -1)
            {
                MessageBox.Show("Please select an entry to edit.");
                return;
            }

            JournalEntryForm editForm = new JournalEntryForm();
            editForm.LoggedInUserID = loggedInUserID; // Pass logged in user ID
            editForm.EditingEntryID = selectedEntryId; // Pass selected entry ID to edit

            editForm.ShowDialog();

            LoadJournalEntries();  // Refresh after editing
        }

        // When the form loads, load all journal entries
        private void MyJournals_Load(object sender, EventArgs e)
        {
            LoadJournalEntries();
        }
    }
}
