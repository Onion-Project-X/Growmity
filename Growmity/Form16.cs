using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form16 : Form
    {
        private readonly int communityId;

        // Creates an unassociated investment form for designer compatibility.
        public Form16()
            : this(0, string.Empty)
        {
        }

        // Initializes the investment form for the selected community.
        public Form16(int selectedCommunityId, string communityName)
        {
            InitializeComponent();
            communityId = selectedCommunityId;
            communityNameTextBox.Text = communityName;
            button1.Click += AddInvestmentButton_Click;
            button2.Click += RemoveInvestmentButton_Click;
        }

        // Validates and transactionally moves wallet funds into an active community investment.
        private void AddInvestmentButton_Click(object sender, System.EventArgs e)
        {
            if (!TryReadAmount(textBox1.Text, out decimal amount))
            {
                MessageBox.Show("Enter a valid amount greater than zero, with no more than two decimal places.", "Invalid amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                "Add $" + amount.ToString("N2") + " to " + communityNameTextBox.Text + "? This amount will be deducted from your wallet.",
                "Confirm investment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            // Keep membership validation, wallet debit, investment insert, and community total atomic.
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable))
                    {
                        EnsureActiveMembership(connection, transaction);

                        using (var command = new System.Data.SqlClient.SqlCommand(
                            "UPDATE Users SET WalletBalance = WalletBalance - @Amount WHERE UserId = @UserId AND WalletBalance >= @Amount",
                            connection,
                            transaction))
                        {
                            command.Parameters.AddWithValue("@Amount", amount);
                            command.Parameters.AddWithValue("@UserId", Session.UserId);
                            if (command.ExecuteNonQuery() != 1)
                            {
                                throw new System.InvalidOperationException("Your wallet balance is insufficient for this investment.");
                            }
                        }

                        using (var command = new System.Data.SqlClient.SqlCommand(
                            "INSERT INTO Investments (CommunityId, UserId, Amount, Notes, Status) VALUES (@CommunityId, @UserId, @Amount, @Notes, 'Active')",
                            connection,
                            transaction))
                        {
                            command.Parameters.AddWithValue("@CommunityId", communityId);
                            command.Parameters.AddWithValue("@UserId", Session.UserId);
                            command.Parameters.AddWithValue("@Amount", amount);
                            command.Parameters.AddWithValue("@Notes", "Additional investment");
                            command.ExecuteNonQuery();
                        }

                        using (var command = new System.Data.SqlClient.SqlCommand(
                            "UPDATE Communities SET CurrentInvestment = CurrentInvestment + @Amount WHERE CommunityId = @CommunityId AND Status = 'Active'",
                            connection,
                            transaction))
                        {
                            command.Parameters.AddWithValue("@Amount", amount);
                            command.Parameters.AddWithValue("@CommunityId", communityId);
                            if (command.ExecuteNonQuery() != 1)
                            {
                                throw new System.InvalidOperationException("The selected community is no longer active.");
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Investment added successfully.", "Investment added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to add investment: " + ex.Message, "Investment error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Validates and transactionally withdraws invested principal back to the user's wallet.
        private void RemoveInvestmentButton_Click(object sender, System.EventArgs e)
        {
            if (!TryReadAmount(textBox2.Text, out decimal amount))
            {
                MessageBox.Show("Enter a valid amount greater than zero, with no more than two decimal places.", "Invalid amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                "Remove $" + amount.ToString("N2") + " of your invested principal from " + communityNameTextBox.Text + " and return it to your wallet? This does not withdraw profit.",
                "Confirm withdrawal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Lock and reduce active investment records before crediting the wallet and community total.
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable))
                    {
                        EnsureActiveMembership(connection, transaction);

                        var investments = new System.Data.DataTable();
                        using (var command = new System.Data.SqlClient.SqlCommand(
                            @"SELECT InvestmentId, Amount
                              FROM Investments WITH (UPDLOCK, HOLDLOCK)
                              WHERE CommunityId = @CommunityId AND UserId = @UserId AND Status = 'Active' AND Amount > 0
                              ORDER BY InvestedAt, InvestmentId",
                            connection,
                            transaction))
                        {
                            command.Parameters.AddWithValue("@CommunityId", communityId);
                            command.Parameters.AddWithValue("@UserId", Session.UserId);
                            using (var adapter = new System.Data.SqlClient.SqlDataAdapter(command))
                            {
                                adapter.Fill(investments);
                            }
                        }

                        decimal availableAmount = 0m;
                        foreach (System.Data.DataRow investment in investments.Rows)
                        {
                            availableAmount += Convert.ToDecimal(investment["Amount"]);
                        }

                        if (amount > availableAmount)
                        {
                            throw new System.InvalidOperationException("You cannot remove more than your active investment in this community (" + availableAmount.ToString("N2") + ").");
                        }

                        decimal amountRemaining = amount;
                        foreach (System.Data.DataRow investment in investments.Rows)
                        {
                            if (amountRemaining == 0m)
                            {
                                break;
                            }

                            decimal investmentAmount = Convert.ToDecimal(investment["Amount"]);
                            decimal amountToRemove = Math.Min(investmentAmount, amountRemaining);
                            using (var command = new System.Data.SqlClient.SqlCommand(
                                @"UPDATE Investments
                                  SET Amount = Amount - @Amount,
                                      Status = CASE WHEN Amount - @Amount = 0 THEN 'Withdrawn' ELSE Status END
                                  WHERE InvestmentId = @InvestmentId AND UserId = @UserId AND CommunityId = @CommunityId AND Status = 'Active' AND Amount >= @Amount",
                                connection,
                                transaction))
                            {
                                command.Parameters.AddWithValue("@Amount", amountToRemove);
                                command.Parameters.AddWithValue("@InvestmentId", Convert.ToInt32(investment["InvestmentId"]));
                                command.Parameters.AddWithValue("@UserId", Session.UserId);
                                command.Parameters.AddWithValue("@CommunityId", communityId);
                                if (command.ExecuteNonQuery() != 1)
                                {
                                    throw new System.InvalidOperationException("An investment changed while processing. Please try again.");
                                }
                            }

                            amountRemaining -= amountToRemove;
                        }

                        using (var command = new System.Data.SqlClient.SqlCommand(
                            "UPDATE Users SET WalletBalance = WalletBalance + @Amount WHERE UserId = @UserId",
                            connection,
                            transaction))
                        {
                            command.Parameters.AddWithValue("@Amount", amount);
                            command.Parameters.AddWithValue("@UserId", Session.UserId);
                            if (command.ExecuteNonQuery() != 1)
                            {
                                throw new System.InvalidOperationException("Your account could not be updated.");
                            }
                        }

                        using (var command = new System.Data.SqlClient.SqlCommand(
                            "UPDATE Communities SET CurrentInvestment = CurrentInvestment - @Amount WHERE CommunityId = @CommunityId AND CurrentInvestment >= @Amount",
                            connection,
                            transaction))
                        {
                            command.Parameters.AddWithValue("@Amount", amount);
                            command.Parameters.AddWithValue("@CommunityId", communityId);
                            if (command.ExecuteNonQuery() != 1)
                            {
                                throw new System.InvalidOperationException("The community investment total is insufficient to process this withdrawal.");
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Investment removed and returned to your wallet.", "Investment removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to remove investment: " + ex.Message, "Investment error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Verifies within the transaction that the user manages or actively belongs to this active community.
        private void EnsureActiveMembership(System.Data.SqlClient.SqlConnection connection, System.Data.SqlClient.SqlTransaction transaction)
        {
            using (var command = new System.Data.SqlClient.SqlCommand(
                @"SELECT COUNT(1)
                  FROM Communities c WITH (UPDLOCK, HOLDLOCK)
                  LEFT JOIN CommunityMembers cm WITH (UPDLOCK, HOLDLOCK)
                    ON cm.CommunityId = c.CommunityId AND cm.UserId = @UserId AND cm.Status = 'Active'
                  WHERE c.CommunityId = @CommunityId AND c.Status = 'Active'
                    AND (cm.MembershipId IS NOT NULL OR c.ManagerId = @UserId)",
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("@UserId", Session.UserId);
                command.Parameters.AddWithValue("@CommunityId", communityId);
                if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                {
                    throw new System.InvalidOperationException("You must be an active member or the manager of this active community to change its investments.");
                }
            }
        }

        // Parses a positive amount using the current culture and permits at most two decimal places.
        private static bool TryReadAmount(string text, out decimal amount)
        {
            return decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.CurrentCulture, out amount)
                && amount > 0m
                && decimal.Round(amount, 2) == amount;
        }

        // Closes the investment editor without saving additional changes.
        private void BackButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
