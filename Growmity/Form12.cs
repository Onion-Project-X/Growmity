using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form12 : Form
    {
        private readonly int _requestId;

        // Supports the legacy call shape when no request ID is available.
        public Form12(string applicant, string community, string reviewNotes)
            : this(0, applicant, community, reviewNotes) { }

        // Initializes the decline confirmation with the selected request details.
        public Form12(int requestId, string applicant, string community, string reviewNotes)
        {
            InitializeComponent();
            _requestId = requestId;
            applicantValueLabel.Text = applicant;
            communityValueLabel.Text = community;
            reviewNotesTextBox.Text = reviewNotes;
            confirmDeclineButton.Click += ConfirmDeclineButton_Click;
        }

        // Saves the decline status, manager notes, and reason for the selected request.
        private void ConfirmDeclineButton_Click(object sender, EventArgs e)
        {
            if (_requestId == 0)
            {
                Close();
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery(
                    "UPDATE JoinRequests SET Status = 'Declined', ReviewNotes = @Notes, DeclineReason = @Reason WHERE RequestId = @Id",
                    new SqlParameter("@Notes", reviewNotesTextBox.Text.Trim()),
                    new SqlParameter("@Reason", declineReasonTextBox.Text.Trim()),
                    new SqlParameter("@Id", _requestId));

                MessageBox.Show("Member request declined.", "Declined", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error declining request: " + ex.Message);
            }
        }

        // Closes the decline confirmation without changing the request.
        private void BackButton_Click(object sender, EventArgs e) => Close();

        // Reserved designer handler for the community label.
        private void communityLabel_Click(object sender, EventArgs e) { }
    }
}