using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, EventArgs e) => Close();
        private void titleLabel_Click(object sender, EventArgs e) { }
        private void reviewNoteLabel_Click(object sender, EventArgs e) { }
        private void locationLabel_Click(object sender, EventArgs e) { }
        private void purposeTextBox_TextChanged(object sender, EventArgs e) { }
        private void locationTextBox_TextChanged(object sender, EventArgs e) { }

        private void submitApplicationButton_Click(object sender, EventArgs e)
        {
            string name = communityNameTextBox.Text.Trim();
            string category = categoryComboBox.SelectedItem?.ToString() ?? "";
            string location = locationTextBox.Text.Trim();
            DateTime startDate = startDatePicker.Value.Date;
            string purpose = purposeTextBox.Text.Trim();
            string activities = activitiesTextBox.Text.Trim();
            int expectedMembers = (int)memberCapacityNumericUpDown.Value;
            string email = contactEmailTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Community name and category are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(fundingGoalTextBox.Text.Trim(), out decimal fundingGoal))
            {
                fundingGoal = 0m;
            }

            try
            {
                // Store the applicant's community details as a pending administrator application.
                string query = @"
                    INSERT INTO CommunityApplications
                    (ApplicantUserId, CommunityName, Category, Location, StartDate, Purpose, Activities, ExpectedMembers, FundingGoal, ContactEmail, Status)
                    VALUES
                    (@UserId, @Name, @Category, @Location, @StartDate, @Purpose, @Activities, @Members, @Goal, @Email, 'Pending')";

                DbHelper.ExecuteNonQuery(query,
                    new SqlParameter("@UserId", Session.UserId),
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Category", category),
                    new SqlParameter("@Location", location),
                    new SqlParameter("@StartDate", startDate),
                    new SqlParameter("@Purpose", purpose),
                    new SqlParameter("@Activities", activities),
                    new SqlParameter("@Members", expectedMembers),
                    new SqlParameter("@Goal", fundingGoal),
                    new SqlParameter("@Email", email));

                MessageBox.Show("Application submitted for admin review!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting application: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void descriptionLabel_Click(object sender, EventArgs e)
        {

        }
    }
}