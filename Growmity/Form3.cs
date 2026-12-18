using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void MyCommunitiesButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form4())
            {
                communitiesForm.ShowDialog(this);
            }
        }

        private void JoinCommunityButton_Click(object sender, EventArgs e)
        {
            using (var communitiesForm = new Form5())
            {
                communitiesForm.ShowDialog(this);
            }
        }

        private void CreateCommunityButton_Click(object sender, EventArgs e)
        {
            using (var applicationForm = new Form6())
            {
                applicationForm.ShowDialog(this);
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void balanceLabel_Click(object sender, EventArgs e)
        {

        }

        private void investmentGroupBox_Enter(object sender, EventArgs e)
        {

        }
    }
}
