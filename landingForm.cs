using System;
using System.Windows.Forms;

namespace JournalingApp
{
    public partial class landingForm : Form
    {
        private bool isLoggedIn = false; // Tracking the user logging activity (0 or 1)
        private string loggedInUser = ""; // Variable for storing username of the logged-in user to display it later on
        public int loggedInUserId = -1; // Variable for storing the user ID to identify which user is logged-in across other froms (-1 for default, no logged in user)

        public landingForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized; // Maximize the window to full screen when user runs the program 
        }

        // When form loads, update the menu items according to the login status
        private void landingForm_Load(object sender, EventArgs e)
        {
            UpdateMenu();
        }

        // This method updates the menu strip based on login status
        private void UpdateMenu()
        {
            landingMenuStrip.Items.Clear(); // Clear old items

            if (!isLoggedIn)
            {
                // If not logged in, show Register, Login, Exit ONLY
                // Three parameters : Items Label, Image or Icon, and onClick Event

                landingMenuStrip.Items.Add("Register", null, registerToolStripMenuItem_Click);
                landingMenuStrip.Items.Add("Login", null, loginToolStripMenuItem_Click);
                landingMenuStrip.Items.Add("Exit", null, exitToolStripMenuItem_Click);
            }
            else
            {
                // If logged in, show welcome and options user can use in this program

                landingMenuStrip.Items.Add($"Welcome: {loggedInUser}");
                landingMenuStrip.Items.Add("New Entry", null, newEntryToolStripMenuItem_Click);
                landingMenuStrip.Items.Add("Manage Journals", null, dashboardToolStripMenuItem_Click);
                landingMenuStrip.Items.Add("Stats", null, statsToolStripMenuItem_Click);
                landingMenuStrip.Items.Add("Logout", null, logoutToolStripMenuItem_Click);
            }
        }

        // This is called by LoginForm to set login data declared above
        public void SetLogin(string username, int userId)
        {
            isLoggedIn = true;
            loggedInUser = username;
            loggedInUserId = userId;

            UpdateMenu(); // Refresh the menu
            MessageBox.Show($"Welcome, {username}!", "Login Successful");
        }

        // Open the Register Form
        private void registerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.ShowDialog();
        }

        // Open the Login Form, pass control back to this form, when login activity finishes
        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Owner = this; // Get back to landingForm
            loginForm.ShowDialog();
        }

        // Exit the application
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Open Journal Entry form
        private void newEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!isLoggedIn)
            {
                MessageBox.Show("Please log in first.");
                return;
            }

            JournalEntryForm entryForm = new JournalEntryForm(); // Creating an instance of the JournalEntryForm to show it and use it
            entryForm.LoggedInUserID = loggedInUserId; // Pass the logged in user id to manage the database entries belonging to this user
            entryForm.ShowDialog();
        }

        // Open My Journals (Dashboard)
        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!isLoggedIn)
            {
                MessageBox.Show("Please log in first.");
                return;
            }

            MyJournals journalForm = new MyJournals(loggedInUserId);
            journalForm.ShowDialog();
        }

        // Open Stats Form
        private void statsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!isLoggedIn)
            {
                MessageBox.Show("Please log in first.");
                return;
            }

            StatsForm statsForm = new StatsForm();
            statsForm.LoggedInUserID = loggedInUserId;
            statsForm.ShowDialog();
        }

        // Logout the user, setting all the fields to a logged-out user
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isLoggedIn = false;
            loggedInUser = "";
            loggedInUserId = -1;
            UpdateMenu();
            MessageBox.Show("You have been logged out.");
        }
    }
}
