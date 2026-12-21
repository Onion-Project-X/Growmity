using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form9 : Form
    {
        // Initializes the manager investment form and connects its submit action.
        public Form9()
        {
            InitializeComponent();
            Load += Form9_Load;
            submitInvestmentButton.Click += SubmitInvestmentButton_Click;
        }

        // Loads active communities managed by the signed-in manager into the selector.
        private void Form9_Load(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT CommunityId, CommunityName
                    FROM Communities
                    WHERE ManagerId = @ManagerId AND Status = 'Active'";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter("@ManagerId", Session.UserId));
                communityComboBox.DataSource = dt;
                communityComboBox.DisplayMember = "CommunityName";
                communityComboBox.ValueMember = "CommunityId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading communities: " + ex.Message);
            }
        }

        // Validates the investment, checks wallet funds, then records the investment and updates totals.
        private void SubmitInvestmentButton_Click(object sender, EventArgs e)
        {
            if (communityComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a community.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int communityId = Convert.ToInt32(communityComboBox.SelectedValue);
            decimal amount = amountNumericUpDown.Value;
            string notes = notesTextBox.Text.Trim();

            if (amount <= 0)
            {
                MessageBox.Show("Please enter an amount greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object balObj = DbHelper.ExecuteScalar(
                    "SELECT WalletBalance FROM Users WHERE UserId = @UserId",
                    new SqlParameter("@UserId", Session.UserId));
                decimal balance = balObj != null && balObj != DBNull.Value ? Convert.ToDecimal(balObj) : 0m;

                if (balance < amount)
                {
                    MessageBox.Show("Insufficient wallet balance. Current balance: $" + balance.ToString("N2"), "Insufficient Funds", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DbHelper.ExecuteNonQuery(
                    "UPDATE Users SET WalletBalance = WalletBalance - @Amount WHERE UserId = @UserId",
                    new SqlParameter("@Amount", amount),
                    new SqlParameter("@UserId", Session.UserId));

                DbHelper.ExecuteNonQuery(
                    "INSERT INTO Investments (CommunityId, UserId, Amount, Notes, Status) VALUES (@CommunityId, @UserId, @Amount, @Notes, 'Active')",
                    new SqlParameter("@CommunityId", communityId),
                    new SqlParameter("@UserId", Session.UserId),
                    new SqlParameter("@Amount", amount),
                    new SqlParameter("@Notes", notes));

                DbHelper.ExecuteNonQuery(
                    "UPDATE Communities SET CurrentInvestment = CurrentInvestment + @Amount WHERE CommunityId = @CommunityId",
                    new SqlParameter("@Amount", amount),
                    new SqlParameter("@CommunityId", communityId));

                MessageBox.Show("Investment of $" + amount.ToString("N2") + " recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting investment: " + ex.Message);
            }
        }

        // Closes the investment form without submitting it.
        private void BackButton_Click(object sender, EventArgs e) => Close();

        // Reserved designer handler; submission is handled by SubmitInvestmentButton_Click.
        private void submitInvestmentButton_Click_1(object sender, EventArgs e)
        {

        }
    }
}