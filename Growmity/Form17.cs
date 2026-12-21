using System.Windows.Forms;

namespace Growmity
{
    public partial class Form17 : Form
    {
        // Initializes the compact modal dialog used to enter a wallet-credit amount.
        public Form17()
        {
            InitializeComponent();
        }

        // Returns the amount entered by the user for the caller to validate and save.
        public decimal AmountToAdd
        {
            get { return amountNumericUpDown.Value; }
        }

        // Accepts the entered amount and signals the calling dashboard to continue.
        private void AddButton_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        // Cancels the dialog so the caller leaves the wallet unchanged.
        private void CancelButton_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
