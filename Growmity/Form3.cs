using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form3 : Form
    {
        // Initializes the user dashboard and wires up wallet actions.
        public Form3()
        {
            InitializeComponent();
            Load += Form3_Load;
            addMoneyButton.Click += AddMoneyButton_Click;
        }

        // Displays the signed-in user's name and loads the latest wallet and investment totals.
        private void Form3_Load(object sender, EventArgs e)
        {
            welcomeLabel.Text = "Welcome, " + Session.FullName;
            RefreshDashboard();
        }

        // Queries the current wallet and aggregate investments, then updates dashboard labels.
        private void RefreshDashboard()
        {
            try
            {
                object bal = DbHelper.ExecuteScalar(
                    "SELECT WalletBalance FROM Users WHERE UserId = @UserId",
                    new SqlParameter("@UserId", Session.UserId));
                decimal balance = bal != null && bal != DBNull.Value ? Convert.ToDecimal(bal) : 0m;
                balanceLabel.Text = "$" + balance.ToString("N2");

                object inv = DbHelper.ExecuteScalar(
                    "SELECT ISNULL(SUM(Amount), 0) FROM Investments WHERE UserId = @UserId",
                    new SqlParameter("@UserId", Session.UserId));
                decimal invested = inv != null && inv != DBNull.Value ? Convert.ToDecimal(inv) : 0m;
                investedAmountLabel.Text = "$" + invested.ToString("N2");

                investmentEmptyLabel.Text = invested > 0
                    ? "Active investments across your communities."
                    : "Your community investments will appear here.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
            }
        }

        // Collects a wallet-credit amount and saves it for the signed-in user.
        private void AddMoneyButton_Click(object sender, EventArgs e)
        {
            using (var amountForm = new Form17())
            {
                if (amountForm.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                decimal amountToAdd = amountForm.AmountToAdd;
                try
                {
                    int updatedRows = DbHelper.ExecuteNonQuery(
                        "UPDATE Users SET WalletBalance = WalletBalance + @Amount WHERE UserId = @UserId",
                        new SqlParameter("@Amount", amountToAdd),
                        new SqlParameter("@UserId", Session.UserId));

                    if (updatedRows != 1)
                    {
                        throw new InvalidOperationException("The signed-in user account could not be found.");
                    }

                    RefreshDashboard();
                    MessageBox.Show(
                        "$" + amountToAdd.ToString("N2") + " added to your wallet. This is a wallet balance update; no payment was processed.",
                        "Wallet Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding money: " + ex.Message, "Wallet error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Opens the list of communities this user has joined, then refreshes dashboard totals.
        private void MyCommunitiesButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form4()) communitiesForm.ShowDialog(this);
            RefreshDashboard();
        }

        // Opens active communities and the user's join-request workflow.
        private void JoinCommunityButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form5()) communitiesForm.ShowDialog(this);
            RefreshDashboard();
        }

        // Opens the form for submitting a new community application.
        private void CreateCommunityButton_Click(object sender, EventArgs e)
        {
            using (var applicationForm = new Form6()) applicationForm.ShowDialog(this);
        }

        // Opens joined communities so the user can choose one for an investment change.
        private void ManageCommunityMoneyButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form4()) communitiesForm.ShowDialog(this);
            RefreshDashboard();
        }

        // Closes the dashboard and returns control to the sign-in flow.
        private void LogoutButton_Click(object sender, EventArgs e) => Close();

        // Reserved designer handler for the displayed wallet balance.
        private void balanceLabel_Click(object sender, EventArgs e) { }

        // Reserved designer handler for the investment summary group.
        private void investmentGroupBox_Enter(object sender, EventArgs e) { }
    }
}