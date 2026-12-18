using System.Windows.Forms;

namespace Growmity
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        private void LogOutButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        private void ReviewMemberRequestButton_Click(object sender, System.EventArgs e)
        {
            using (var reviewForm = new Form8())
            {
                reviewForm.ShowDialog(this);
            }
        }

        private void ManagedCommunitiesButton_Click(object sender, System.EventArgs e)
        {
            using (var communitiesForm = new Form14())
            {
                communitiesForm.ShowDialog(this);
            }
        }

        private void MembershipsButton_Click(object sender, System.EventArgs e)
        {
            using (var membershipsForm = new Form15())
            {
                membershipsForm.ShowDialog(this);
            }
        }

        private void InvestInManagedCommunityButton_Click(object sender, System.EventArgs e)
        {
            using (var investmentForm = new Form9())
            {
                investmentForm.ShowDialog(this);
            }
        }

        private void ApplyToJoinButton_Click(object sender, System.EventArgs e)
        {
            using (var applicationForm = new Form10())
            {
                applicationForm.ShowDialog(this);
            }
        }

    }
}
