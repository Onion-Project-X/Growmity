using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            Load += Form4_Load;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT c.CommunityId,
                           c.CommunityName,
                           ISNULL(SUM(i.Amount), 0) AS Investment,
                           ISNULL(SUM(i.Profit), 0) AS Profit
                    FROM CommunityMembers cm
                    INNER JOIN Communities c ON cm.CommunityId = c.CommunityId
                    LEFT JOIN Investments i ON i.CommunityId = c.CommunityId AND i.UserId = cm.UserId
                    WHERE cm.UserId = @UserId
                    GROUP BY c.CommunityId, c.CommunityName";

                // Load the signed-in user's communities and their stored investment and profit totals.
                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter("@UserId", Session.UserId));
                communitiesDataGridView.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    communitiesDataGridView.Rows.Add(
                        row["CommunityId"],
                        row["CommunityName"].ToString(),
                        "$" + Convert.ToDecimal(row["Investment"]).ToString("N2"),
                        "$" + Convert.ToDecimal(row["Profit"]).ToString("N2"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading communities: " + ex.Message);
            }
        }

        private void AddInvestmentButton_Click(object sender, EventArgs e)
        {
            if (communitiesDataGridView.CurrentRow == null || communitiesDataGridView.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select one of your communities first.", "Add investment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedCommunityId = Convert.ToInt32(communitiesDataGridView.CurrentRow.Cells["communityIdColumn"].Value);
            string communityName = Convert.ToString(communitiesDataGridView.CurrentRow.Cells["communityColumn"].Value);
            if (selectedCommunityId <= 0 || string.IsNullOrWhiteSpace(communityName))
            {
                MessageBox.Show("The selected row does not contain a community.", "Add investment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var investmentForm = new Form16(selectedCommunityId, communityName))
            {
                investmentForm.ShowDialog(this);
            }

            Form4_Load(this, EventArgs.Empty);
        }

        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}