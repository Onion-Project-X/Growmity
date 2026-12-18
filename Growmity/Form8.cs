using System.Windows.Forms;

namespace Growmity
{
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
        }

        public Form8(string applicant, string community, string requestDate)
            : this()
        {
            applicantValueLabel.Text = applicant;
            communityValueLabel.Text = community;
            requestDateValueLabel.Text = requestDate;
        }

        private void ApproveButton_Click(object sender, System.EventArgs e)
        {
            using (var approvalForm = new Form11(applicantValueLabel.Text, communityValueLabel.Text, reviewNotesTextBox.Text))
            {
                approvalForm.ShowDialog(this);
            }
        }

        private void DeclineButton_Click(object sender, System.EventArgs e)
        {
            using (var declineForm = new Form12(applicantValueLabel.Text, communityValueLabel.Text, reviewNotesTextBox.Text))
            {
                declineForm.ShowDialog(this);
            }
        }

        private void BackButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
