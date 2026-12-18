using System.Windows.Forms;

namespace Growmity
{
    public partial class Form12 : Form
    {
        public Form12(string applicant, string community, string reviewNotes)
        {
            InitializeComponent();
            applicantValueLabel.Text = applicant;
            communityValueLabel.Text = community;
            reviewNotesTextBox.Text = reviewNotes;
        }

        private void BackButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        private void communityLabel_Click(object sender, System.EventArgs e)
        {

        }
    }
}
