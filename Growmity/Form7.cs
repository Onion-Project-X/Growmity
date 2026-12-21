using System;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form7 : Form
    {
        // Initializes the manager dashboard and its navigation controls.
        public Form7()
        {
            InitializeComponent();
        }

        // Closes the dashboard and returns to the previous form.
        private void BackButton_Click(object sender, EventArgs e) => Close();

        // Logs out by closing the manager dashboard.
        private void LogOutButton_Click(object sender, EventArgs e) => Close();

        // Opens the manager's pending member-request review workflow.
        private void ReviewMemberRequestButton_Click(object sender, EventArgs e)
        {
            using (var reviewForm = new Form8()) reviewForm.ShowDialog(this);
        }

        // Opens communities managed by the signed-in manager.
        private void ManagedCommunitiesButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form14()) communitiesForm.ShowDialog(this);
        }

        // Opens the manager's membership list and investment actions.
        private void MembershipsButton_Click(object sender, EventArgs e)
        {
            using (var membershipsForm = new Form15()) membershipsForm.ShowDialog(this);
        }

        // Opens managed communities to select a community for an investment change.
        private void InvestInManagedCommunityButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form14()) communitiesForm.ShowDialog(this);
        }

        // Opens the manager's application-to-join-community screen.
        private void ApplyToJoinButton_Click(object sender, EventArgs e)
        {
            using (var applicationForm = new Form10()) applicationForm.ShowDialog(this);
        }
    }
}