using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            Load += Form3_Load;
            addMoneyButton.Click += AddMoneyButton_Click;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            welcomeLabel.Text = "Welcome, " + Session.FullName;
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            try
            {
                // Read and display the signed-in user's saved wallet balance.
                object bal = DbHelper.ExecuteScalar(
                    "SELECT WalletBalance FROM Users WHERE UserId = @UserId",
                    new SqlParameter("@UserId", Session.UserId));
                decimal balance = bal != null && bal != DBNull.Value ? Convert.ToDecimal(bal) : 0m;
                balanceLabel.Text = "$" + balance.ToString("N2");

                // Sum this user's stored investments and update the dashboard total.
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
                    // Add the confirmed amount to the signed-in user's stored wallet balance.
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

        private void MyCommunitiesButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form4()) communitiesForm.ShowDialog(this);
            RefreshDashboard();
        }

        private void JoinCommunityButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form5()) communitiesForm.ShowDialog(this);
            RefreshDashboard();
        }

        private void CreateCommunityButton_Click(object sender, EventArgs e)
        {
            using (var applicationForm = new Form6()) applicationForm.ShowDialog(this);
        }

        private void ManageCommunityMoneyButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form4()) communitiesForm.ShowDialog(this);
            RefreshDashboard();
        }

        private void LogoutButton_Click(object sender, EventArgs e) => Close();

        private void balanceLabel_Click(object sender, EventArgs e) { }

        private void investmentGroupBox_Enter(object sender, EventArgs e) { }
    }
}