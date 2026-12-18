using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form15 : Form
    {
        public Form15()
        {
            InitializeComponent();
            Load += Form15_Load;
        }

        private void Form15_Load(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT c.CommunityName, cm.MemberRole, cm.JoinedDate, cm.Status
                    FROM CommunityMembers cm
                    INNER JOIN Communities c ON cm.CommunityId = c.CommunityId
                    WHERE cm.UserId = @UserId";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter("@UserId", Session.UserId));
                membershipsGrid.Rows.Clear();

                foreach (DataRow r in dt.Rows)
                {
                    membershipsGrid.Rows.Add(
                        r["CommunityName"].ToString(),
                        r["MemberRole"].ToString(),
                        Convert.ToDateTime(r["JoinedDate"]).ToShortDateString(),
                        r["Status"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading memberships: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, EventArgs e) => Close();
    }
}