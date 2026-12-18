using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
            Load += Form14_Load;
        }

        private void Form14_Load(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT c.CommunityName, COUNT(cm.MembershipId) AS Members,
                           c.CurrentInvestment, c.TotalProfit
                    FROM Communities c
                    LEFT JOIN CommunityMembers cm ON c.CommunityId = cm.CommunityId
                    WHERE c.ManagerId = @ManagerId
                    GROUP BY c.CommunityName, c.CurrentInvestment, c.TotalProfit";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter("@ManagerId", Session.UserId));
                communitiesGrid.Rows.Clear();

                foreach (DataRow r in dt.Rows)
                {
                    communitiesGrid.Rows.Add(
                        r["CommunityName"].ToString(),
                        r["Members"].ToString(),
                        "$" + Convert.ToDecimal(r["CurrentInvestment"]).ToString("N2"),
                        "$" + Convert.ToDecimal(r["TotalProfit"]).ToString("N2"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading managed communities: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}