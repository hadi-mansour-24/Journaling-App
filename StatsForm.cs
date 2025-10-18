using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data.SqlClient;

namespace JournalingApp
{
    public partial class StatsForm : Form
    {
        // Connection string to SQL Server database
        private string connectionString = @"Data Source=DESKTOP-LF8T2SB\SQLEXPRESS;Initial Catalog=JournalingAppDB;Integrated Security=True;";

        // Field for logged-in user's ID 
        public int LoggedInUserID = -1;

        // This DataTable will hold journal entries loaded from database
        private DataTable userEntriesTable = new DataTable();

        public StatsForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.Load += StatsForm_Load;
        }

        private void StatsForm_Load(object sender, EventArgs e)
        {
            // Check if user ID was set
            if (LoggedInUserID == -1)
            {
                MessageBox.Show("User ID not set. Cannot load stats.");
                this.Close();
                return;
            }

            LoadUserEntries();   // Load entries for this user into userEntriesTable
            LoadStats();         // Calculate and show total and last entry date
            LoadMoodChart();     // Create and display mood pie chart
        }

        // Load all journal entries for the logged-in user from the database
        private void LoadUserEntries()
        {
            try
            {
                // Clear previous data
                userEntriesTable.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Select entries where UserID matches current user
                    string query = "SELECT EntryID, EntryDate, Title, Mood, Content FROM JournalEntries WHERE UserID = " + LoggedInUserID + " ORDER BY EntryDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            userEntriesTable.Load(reader);  // Load data into DataTable
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading entries: " + ex.Message);
            }
        }

        // Calculate and display total journals and last entry date
        private void LoadStats()
        {
            int totalEntries = userEntriesTable.Rows.Count;  // Number of rows = total entries

            lblTotalJournals.Text = $"Total Journals: {totalEntries}";

            if (totalEntries > 0)
            {
                // Find the latest date by looping through rows
                DateTime lastEntryDate = DateTime.MinValue;

                foreach (DataRow row in userEntriesTable.Rows)
                {
                    DateTime entryDate = Convert.ToDateTime(row["EntryDate"]);

                    if (entryDate > lastEntryDate)
                    {
                        lastEntryDate = entryDate;
                    }
                }

                lblLastEntryDate.Text = $"Last Entry: {lastEntryDate.ToShortDateString()}";
            }
            else
            {
                lblLastEntryDate.Text = "Last Activity: No activity yet";
            }
        }

        // Create a pie chart showing count of each mood
        private void LoadMoodChart()
        {
            // Clear previous data
            chartMood.Series.Clear();

            // Dictionary to count entries per mood
            var moodCounts = new System.Collections.Generic.Dictionary<string, int>();

            // Count moods by looping all entries
            foreach (DataRow row in userEntriesTable.Rows)
            {
                string mood = row["Mood"].ToString();

                if (moodCounts.ContainsKey(mood))
                {
                    moodCounts[mood]++;
                }
                else
                {
                    moodCounts[mood] = 1;
                }
            }

            // Create new series for the chart
            Series series = new Series("Moods")
            {
                ChartType = SeriesChartType.Pie
            };

            // Add series to chart control
            chartMood.Series.Add(series);

            // Add data points to the pie chart for each mood
            foreach (var kvp in moodCounts)
            {
                series.Points.AddXY(kvp.Key, kvp.Value);
            }

            // Add a legend to the chart
            chartMood.Legends.Clear();
            chartMood.Legends.Add(new Legend("Legend"));
        }
    }
}
