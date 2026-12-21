using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            Load += Form5_Load;
            joinCommunityButton.Click += JoinCommunityButton_Click;
        }

        private void Form5_Load(object sender, EventArgs e) => LoadCommunities();

        private void LoadCommunities()
        {
            try
            {
                string query = @"
                    SELECT c.CommunityId, c.CommunityName, c.PreviousInvestment, c.CurrentInvestment, c.TotalProfit,
                           CASE
                               WHEN EXISTS (SELECT 1 FROM CommunityMembers cm WHERE cm.CommunityId = c.CommunityId AND cm.UserId = @UserId) THEN 'Joined'
                               WHEN EXISTS (SELECT 1 FROM JoinRequests jr WHERE jr.CommunityId = c.CommunityId AND jr.ApplicantUserId = @UserId AND jr.Status = 'Pending') THEN 'Pending'
                               ELSE 'Open'
                           END AS MembershipStatus
                    FROM Communities c
                    WHERE c.Status = 'Active'";

                // Fetch active communities and the user's current membership or request status.
                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter("@UserId", Session.UserId));
                communitiesDataGridView.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    int idx = communitiesDataGridView.Rows.Add(
                        row["CommunityName"].ToString(),
                        "$" + Convert.ToDecimal(row["PreviousInvestment"]).ToString("N2"),
                        "$" + Convert.ToDecimal(row["CurrentInvestment"]).ToString("N2"),
                        "$" + Convert.ToDecimal(row["TotalProfit"]).ToString("N2"),
                        row["MembershipStatus"].ToString());

                    communitiesDataGridView.Rows[idx].Tag = Convert.ToInt32(row["CommunityId"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading communities: " + ex.Message);
            }
        }

        private void JoinCommunityButton_Click(object sender, EventArgs e)
        {
            if (communitiesDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a community first.", "Select Community", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selected = communitiesDataGridView.SelectedRows[0];
            string status = selected.Cells["membershipColumn"].Value.ToString();
            if (status != "Open")
            {
                MessageBox.Show("You are already " + status + " for this community.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int communityId = (int)selected.Tag;

            try
            {
                string query = @"
                    INSERT INTO JoinRequests (CommunityId, ApplicantUserId, Reason, Status)
                    VALUES (@CommunityId, @UserId, 'Requested via Join Community screen', 'Pending')";

                // Store a pending join request for the selected community and signed-in user.
                DbHelper.ExecuteNonQuery(query,
                    new SqlParameter("@CommunityId", communityId),
                    new SqlParameter("@UserId", Session.UserId));

                MessageBox.Show("Join request submitted for manager review!", "Request Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCommunities();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting request: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}