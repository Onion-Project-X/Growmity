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

        private void AddMoneyButton_Click(object sender, EventArgs e)
        {
            // Adds $100 per click (you can replace with an input prompt if needed)
            decimal amountToAdd = 100.00m;
            try
            {
                DbHelper.ExecuteNonQuery(
                    "UPDATE Users SET WalletBalance = WalletBalance + @Amount WHERE UserId = @UserId",
                    new SqlParameter("@Amount", amountToAdd),
                    new SqlParameter("@UserId", Session.UserId));

                RefreshDashboard();
                MessageBox.Show("$100.00 added to your wallet!", "Wallet Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding money: " + ex.Message);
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

        private void LogoutButton_Click(object sender, EventArgs e) => Close();
        private void balanceLabel_Click(object sender, EventArgs e) { }
        private void investmentGroupBox_Enter(object sender, EventArgs e) { }
    }
}