using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form10 : Form
    {
        private DataTable _communitiesTable;

        // Initializes the join-application form and connects community selection events.
        public Form10()
        {
            InitializeComponent();
            Load += Form10_Load;
            communityComboBox.SelectedIndexChanged += CommunityComboBox_SelectedIndexChanged;
            submitApplicationButton.Click += SubmitApplicationButton_Click;
        }

        // Loads active communities and makes the displayed manager name read-only.
        private void Form10_Load(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT c.CommunityId, c.CommunityName, ISNULL(u.FullName, 'Unassigned') AS ManagerName
                    FROM Communities c
                    LEFT JOIN Users u ON c.ManagerId = u.UserId
                    WHERE c.Status = 'Active'";

                _communitiesTable = DbHelper.ExecuteQuery(query);
                communityComboBox.DataSource = _communitiesTable;
                communityComboBox.DisplayMember = "CommunityName";
                communityComboBox.ValueMember = "CommunityId";
                managerTextBox.ReadOnly = true;

                UpdateManagerField();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading communities: " + ex.Message);
            }
        }

        // Updates the manager display whenever a different community is selected.
        private void CommunityComboBox_SelectedIndexChanged(object sender, EventArgs e) => UpdateManagerField();

        // Copies the selected community's manager name into the read-only field.
        private void UpdateManagerField()
        {
            if (communityComboBox.SelectedItem is DataRowView drv)
            {
                managerTextBox.Text = drv["ManagerName"].ToString();
            }
        }

        // Validates and stores a pending join request for the selected community.
        private void SubmitApplicationButton_Click(object sender, EventArgs e)
        {
            if (communityComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a community.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int communityId = Convert.ToInt32(communityComboBox.SelectedValue);
            string reason = reasonTextBox.Text.Trim();
            string experience = experienceTextBox.Text.Trim();

            if (string.IsNullOrEmpty(reason))
            {
                MessageBox.Show("Please explain why you want to join this community.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"
                    INSERT INTO JoinRequests (CommunityId, ApplicantUserId, Reason, Experience, Status)
                    VALUES (@CommunityId, @UserId, @Reason, @Experience, 'Pending')";

                DbHelper.ExecuteNonQuery(query,
                    new SqlParameter("@CommunityId", communityId),
                    new SqlParameter("@UserId", Session.UserId),
                    new SqlParameter("@Reason", reason),
                    new SqlParameter("@Experience", experience));

                MessageBox.Show("Join application submitted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting application: " + ex.Message);
            }
        }

        // Closes the join-application form without submitting a request.
        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}