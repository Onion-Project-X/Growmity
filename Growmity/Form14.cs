using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form14 : Form
    {
        // Initializes the managed-communities screen and registers its load handler.
        public Form14()
        {
            InitializeComponent();
            Load += Form14_Load;
        }

        // Loads the manager's communities with membership and investment summaries.
        private void Form14_Load(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT c.CommunityId, c.CommunityName, COUNT(cm.MembershipId) AS Members,
                           c.CurrentInvestment, c.TotalProfit
                    FROM Communities c
                    LEFT JOIN CommunityMembers cm ON c.CommunityId = cm.CommunityId
                    WHERE c.ManagerId = @ManagerId
                    GROUP BY c.CommunityId, c.CommunityName, c.CurrentInvestment, c.TotalProfit";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter("@ManagerId", Session.UserId));
                communitiesGrid.Rows.Clear();

                foreach (DataRow r in dt.Rows)
                {
                    communitiesGrid.Rows.Add(
                        r["CommunityId"],
                        r["CommunityName"].ToString(),
                        r["Members"].ToString(),
                        "$" + Convert.ToDecimal(r["CurrentInvestment"]).ToString("N2"),
                        "$" + Convert.ToDecimal(r["TotalProfit"]).ToString("N2"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading managed communities: " + ex.Message);
            }
        }

        // Opens the investment editor for the selected managed community and reloads the grid.
        private void ManageInvestmentButton_Click(object sender, EventArgs e)
        {
            if (communitiesGrid.CurrentRow == null || communitiesGrid.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select one of your managed communities first.", "Investment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedCommunityId = Convert.ToInt32(communitiesGrid.CurrentRow.Cells["communityIdColumn"].Value);
            string communityName = Convert.ToString(communitiesGrid.CurrentRow.Cells["communityColumn"].Value);
            if (selectedCommunityId <= 0 || string.IsNullOrWhiteSpace(communityName))
            {
                MessageBox.Show("The selected row does not contain a community.", "Investment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var investmentForm = new Form16(selectedCommunityId, communityName))
            {
                investmentForm.ShowDialog(this);
            }

            Form14_Load(this, EventArgs.Empty);
        }

        // Closes the managed-communities screen.
        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}