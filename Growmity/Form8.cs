using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form8 : Form
    {
        private int _currentRequestId = 0;

        public Form8()
        {
            InitializeComponent();
            Load += Form8_Load;
        }

        public Form8(string applicant, string community, string requestDate)
            : this()
        {
            applicantValueLabel.Text = applicant;
            communityValueLabel.Text = community;
            requestDateValueLabel.Text = requestDate;
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            LoadNextPendingRequest();
        }

        private void LoadNextPendingRequest()
        {
            try
            {
                string query = @"
                    SELECT TOP 1 jr.RequestId, u.FullName AS Applicant, c.CommunityName,
                           jr.RequestDate, ISNULL(jr.Reason, '') + CHAR(13) + CHAR(10) + ISNULL(jr.Experience, '') AS Message
                    FROM JoinRequests jr
                    INNER JOIN Users u ON jr.ApplicantUserId = u.UserId
                    INNER JOIN Communities c ON jr.CommunityId = c.CommunityId
                    WHERE c.ManagerId = @ManagerId AND jr.Status = 'Pending'
                    ORDER BY jr.RequestDate ASC";

                // Retrieve the next pending request belonging to a community managed by this account.
                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter("@ManagerId", Session.UserId));

                if (dt.Rows.Count == 0)
                {
                    _currentRequestId = 0;
                    applicantValueLabel.Text = "No pending requests";
                    communityValueLabel.Text = "-";
                    requestDateValueLabel.Text = "-";
                    messageTextBox.Text = "All member join requests for your communities have been reviewed.";
                    reviewNotesTextBox.Clear();
                    approveButton.Enabled = false;
                    declineButton.Enabled = false;
                    return;
                }

                DataRow row = dt.Rows[0];
                _currentRequestId = Convert.ToInt32(row["RequestId"]);
                applicantValueLabel.Text = row["Applicant"].ToString();
                communityValueLabel.Text = row["CommunityName"].ToString();
                requestDateValueLabel.Text = Convert.ToDateTime(row["RequestDate"]).ToShortDateString();
                messageTextBox.Text = row["Message"].ToString().Trim();
                reviewNotesTextBox.Clear();
                approveButton.Enabled = true;
                declineButton.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading request: " + ex.Message);
            }
        }

        private void ApproveButton_Click(object sender, EventArgs e)
        {
            if (_currentRequestId == 0) return;

            using (var approvalForm = new Form11(_currentRequestId, applicantValueLabel.Text, communityValueLabel.Text, reviewNotesTextBox.Text))
            {
                approvalForm.ShowDialog(this);
            }
            LoadNextPendingRequest();
        }

        private void DeclineButton_Click(object sender, EventArgs e)
        {
            if (_currentRequestId == 0) return;

            using (var declineForm = new Form12(_currentRequestId, applicantValueLabel.Text, communityValueLabel.Text, reviewNotesTextBox.Text))
            {
                declineForm.ShowDialog(this);
            }
            LoadNextPendingRequest();
        }

        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}