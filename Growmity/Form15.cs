using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form15 : Form
    {
        public Form15()
        {
            InitializeComponent();
            Load += Form15_Load;
        }

        private void Form15_Load(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT c.CommunityId, c.CommunityName, cm.MemberRole, cm.JoinedDate, cm.Status
                    FROM CommunityMembers cm
                    INNER JOIN Communities c ON cm.CommunityId = c.CommunityId
                    WHERE cm.UserId = @UserId";

                // Read the user's saved community memberships and membership statuses.
                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter("@UserId", Session.UserId));
                membershipsGrid.Rows.Clear();

                foreach (DataRow r in dt.Rows)
                {
                    membershipsGrid.Rows.Add(
                        r["CommunityId"],
                        r["CommunityName"].ToString(),
                        r["MemberRole"].ToString(),
                        Convert.ToDateTime(r["JoinedDate"]).ToShortDateString(),
                        r["Status"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading memberships: " + ex.Message);
            }
        }

        private void AddInvestmentButton_Click(object sender, EventArgs e)
        {
            if (membershipsGrid.CurrentRow == null || membershipsGrid.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select one of your communities first.", "Add investment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedCommunityId = Convert.ToInt32(membershipsGrid.CurrentRow.Cells["communityIdColumn"].Value);
            string communityName = Convert.ToString(membershipsGrid.CurrentRow.Cells["communityColumn"].Value);
            if (selectedCommunityId <= 0 || string.IsNullOrWhiteSpace(communityName))
            {
                MessageBox.Show("The selected row does not contain a community.", "Add investment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var investmentForm = new Form16(selectedCommunityId, communityName))
            {
                investmentForm.ShowDialog(this);
            }

            Form15_Load(this, EventArgs.Empty);
        }

        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}