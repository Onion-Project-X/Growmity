using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form11 : Form
    {
        private readonly int _requestId;

        // Supports the legacy call shape when no request ID is available.
        public Form11(string applicant, string community, string reviewNotes)
            : this(0, applicant, community, reviewNotes) { }

        // Initializes the approval confirmation with the selected request details.
        public Form11(int requestId, string applicant, string community, string reviewNotes)
        {
            InitializeComponent();
            _requestId = requestId;
            applicantValueLabel.Text = applicant;
            communityValueLabel.Text = community;
            reviewNotesTextBox.Text = reviewNotes;
            confirmApprovalButton.Click += ConfirmApprovalButton_Click;
        }

        // Marks the request approved and ensures the applicant is an active community member.
        private void ConfirmApprovalButton_Click(object sender, EventArgs e)
        {
            if (_requestId == 0)
            {
                Close();
                return;
            }

            try
            {
                // Retrieve the request's community and applicant IDs before updating membership.
                DataTable dt = DbHelper.ExecuteQuery(
                    "SELECT CommunityId, ApplicantUserId FROM JoinRequests WHERE RequestId = @Id",
                    new SqlParameter("@Id", _requestId));

                if (dt.Rows.Count > 0)
                {
                    int communityId = Convert.ToInt32(dt.Rows[0]["CommunityId"]);
                    int applicantId = Convert.ToInt32(dt.Rows[0]["ApplicantUserId"]);

                    DbHelper.ExecuteNonQuery(
                        "UPDATE JoinRequests SET Status = 'Approved', ReviewNotes = @Notes WHERE RequestId = @Id",
                        new SqlParameter("@Notes", reviewNotesTextBox.Text.Trim()),
                        new SqlParameter("@Id", _requestId));

                    DbHelper.ExecuteNonQuery(@"
                        IF NOT EXISTS (SELECT 1 FROM CommunityMembers WHERE CommunityId = @CommunityId AND UserId = @UserId)
                        INSERT INTO CommunityMembers (CommunityId, UserId, MemberRole, Status)
                        VALUES (@CommunityId, @UserId, 'Member', 'Active')",
                        new SqlParameter("@CommunityId", communityId),
                        new SqlParameter("@UserId", applicantId));
                }

                MessageBox.Show("Member request approved!", "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error approving request: " + ex.Message);
            }
        }

        // Closes the approval confirmation without changing the request.
        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}