using System.Windows.Forms;

namespace Growmity
{
    public partial class Form17 : Form
    {
        public Form17()
        {
            InitializeComponent();
        }

        // The dashboard reads this amount after the dialog is confirmed, then updates the wallet record.
        public decimal AmountToAdd
        {
            get { return amountNumericUpDown.Value; }
        }

        private void AddButton_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelButton_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
