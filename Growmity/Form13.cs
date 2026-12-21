using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form13 : Form
    {
        // Initializes the administrator dashboard and wires up management actions.
        public Form13()
        {
            InitializeComponent();
            Load += Form13_Load;
            deleteCommunityButton.Click += DeleteCommunityButton_Click;
            reviewApplicationButton.Click += ReviewApplicationButton_Click;
            approveApplicationButton.Click += ApproveApplicationButton_Click;
            rejectApplicationButton.Click += RejectApplicationButton_Click;
            manageMemberButton.Click += ManageMemberButton_Click;
            reviewInvestmentButton.Click += ReviewInvestmentButton_Click;
        }

        // Loads current database data for all administrator dashboard tabs.
        private void Form13_Load(object sender, EventArgs e) => RefreshAllTabs();

        // Refreshes communities, applications, accounts, and investment grids together.
        private void RefreshAllTabs()
        {
            LoadCommunitiesTab();
            LoadApplicationsTab();
            LoadMembersTab();
            LoadInvestmentsTab();
        }

        // Loads communities with manager, category, member count, and status details.
        private void LoadCommunitiesTab()
        {
            string query = @"
                SELECT c.CommunityId, c.CommunityName, ISNULL(u.FullName, 'Unassigned') AS Manager,
                       c.Category, COUNT(cm.MembershipId) AS MemberCount, c.Status
                FROM Communities c
                LEFT JOIN Users u ON c.ManagerId = u.UserId
                LEFT JOIN CommunityMembers cm ON c.CommunityId = cm.CommunityId
                GROUP BY c.CommunityId, c.CommunityName, u.FullName, c.Category, c.Status";

            DataTable dt = DbHelper.ExecuteQuery(query);
            communitiesGrid.Rows.Clear();
            foreach (DataRow r in dt.Rows)
            {
                int idx = communitiesGrid.Rows.Add(
                    r["CommunityName"], r["Manager"], r["Category"], r["MemberCount"], r["Status"]);
                communitiesGrid.Rows[idx].Tag = Convert.ToInt32(r["CommunityId"]);
            }
        }

        // Loads community applications and retains their full records for review actions.
        private void LoadApplicationsTab()
        {
            string query = @"
                SELECT a.ApplicationId, a.CommunityName, u.FullName AS Applicant,
                       a.Category, a.ApplicationDate, a.Status, a.Purpose, a.FundingGoal
                FROM CommunityApplications a
                INNER JOIN Users u ON a.ApplicantUserId = u.UserId
                ORDER BY a.ApplicationDate DESC";

            DataTable dt = DbHelper.ExecuteQuery(query);
            applicationsGrid.Rows.Clear();
            foreach (DataRow r in dt.Rows)
            {
                int idx = applicationsGrid.Rows.Add(
                    r["CommunityName"], r["Applicant"], r["Category"],
                    Convert.ToDateTime(r["ApplicationDate"]).ToShortDateString(), r["Status"]);
                applicationsGrid.Rows[idx].Tag = r;
            }
        }

        // Loads all user accounts and their role and account status.
        private void LoadMembersTab()
        {
            DataTable dt = DbHelper.ExecuteQuery("SELECT UserId, FullName, Email, Role, Status FROM Users");
            membersGrid.Rows.Clear();
            foreach (DataRow r in dt.Rows)
            {
                int idx = membersGrid.Rows.Add(r["FullName"], r["Email"], r["Role"], r["Status"]);
                membersGrid.Rows[idx].Tag = Convert.ToInt32(r["UserId"]);
            }
        }

        // Loads investment records with community, manager, amount, profit, and status.
        private void LoadInvestmentsTab()
        {
            string query = @"
                SELECT i.InvestmentId, c.CommunityName, ISNULL(m.FullName, 'Unassigned') AS Manager,
                       i.Amount, i.Profit, i.Status
                FROM Investments i
                INNER JOIN Communities c ON i.CommunityId = c.CommunityId
                LEFT JOIN Users m ON c.ManagerId = m.UserId
                ORDER BY i.InvestedAt DESC";

            DataTable dt = DbHelper.ExecuteQuery(query);
            investmentsGrid.Rows.Clear();
            foreach (DataRow r in dt.Rows)
            {
                int idx = investmentsGrid.Rows.Add(
                    r["CommunityName"], r["Manager"],
                    "$" + Convert.ToDecimal(r["Amount"]).ToString("N2"),
                    "$" + Convert.ToDecimal(r["Profit"]).ToString("N2"),
                    r["Status"]);
                investmentsGrid.Rows[idx].Tag = Convert.ToInt32(r["InvestmentId"]);
            }
        }

        // Toggles the selected community between active and inactive states.
        private void editCommunityButton_Click(object sender, EventArgs e)
        {
            if (communitiesGrid.SelectedRows.Count == 0) return;
            int id = (int)communitiesGrid.SelectedRows[0].Tag;
            string current = communitiesGrid.SelectedRows[0].Cells["communityStatusColumn"].Value.ToString();
            string next = current == "Active" ? "Inactive" : "Active";

            DbHelper.ExecuteNonQuery("UPDATE Communities SET Status = @Status WHERE CommunityId = @Id",
                new SqlParameter("@Status", next), new SqlParameter("@Id", id));
            RefreshAllTabs();
        }

        // Confirms and deletes the selected community, then refreshes administrator data.
        private void DeleteCommunityButton_Click(object sender, EventArgs e)
        {
            if (communitiesGrid.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Delete this community?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            int id = (int)communitiesGrid.SelectedRows[0].Tag;
            DbHelper.ExecuteNonQuery("DELETE FROM Communities WHERE CommunityId = @Id", new SqlParameter("@Id", id));
            RefreshAllTabs();
        }

        // Displays the selected community application's details for administrator review.
        private void ReviewApplicationButton_Click(object sender, EventArgs e)
        {
            if (applicationsGrid.SelectedRows.Count == 0) return;
            DataRow r = (DataRow)applicationsGrid.SelectedRows[0].Tag;
            MessageBox.Show(
                $"Community: {r["CommunityName"]}\nApplicant: {r["Applicant"]}\nCategory: {r["Category"]}\nFunding Goal: ${Convert.ToDecimal(r["FundingGoal"]):N2}\n\nPurpose:\n{r["Purpose"]}",
                "Application Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Creates an approved community, assigns its applicant as manager, and updates application status.
        private void ApproveApplicationButton_Click(object sender, EventArgs e)
        {
            if (applicationsGrid.SelectedRows.Count == 0) return;
            DataRow r = (DataRow)applicationsGrid.SelectedRows[0].Tag;
            if (r["Status"].ToString() != "Pending")
            {
                MessageBox.Show("This application has already been processed.");
                return;
            }

            int appId = Convert.ToInt32(r["ApplicationId"]);
            DataTable fullApp = DbHelper.ExecuteQuery(
                "SELECT * FROM CommunityApplications WHERE ApplicationId = @Id",
                new SqlParameter("@Id", appId));

            if (fullApp.Rows.Count == 0) return;
            DataRow app = fullApp.Rows[0];
            int applicantId = Convert.ToInt32(app["ApplicantUserId"]);

            object newCommIdObj = DbHelper.ExecuteScalar(@"
                INSERT INTO Communities (CommunityName, Category, Location, StartDate, Purpose, Activities, ExpectedMembers, FundingGoal, ManagerId, Status)
                OUTPUT INSERTED.CommunityId
                VALUES (@Name, @Category, @Location, @StartDate, @Purpose, @Activities, @Members, @Goal, @ManagerId, 'Active')",
                new SqlParameter("@Name", app["CommunityName"]),
                new SqlParameter("@Category", app["Category"]),
                new SqlParameter("@Location", app["Location"]),
                new SqlParameter("@StartDate", app["StartDate"]),
                new SqlParameter("@Purpose", app["Purpose"]),
                new SqlParameter("@Activities", app["Activities"]),
                new SqlParameter("@Members", app["ExpectedMembers"]),
                new SqlParameter("@Goal", app["FundingGoal"]),
                new SqlParameter("@ManagerId", applicantId));

            int newCommId = Convert.ToInt32(newCommIdObj);

            DbHelper.ExecuteNonQuery(
                "INSERT INTO CommunityMembers (CommunityId, UserId, MemberRole, Status) VALUES (@CommId, @UserId, 'Manager', 'Active')",
                new SqlParameter("@CommId", newCommId), new SqlParameter("@UserId", applicantId));

            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET Role = 'Manager' WHERE UserId = @UserId AND Role = 'User'",
                new SqlParameter("@UserId", applicantId));

            DbHelper.ExecuteNonQuery(
                "UPDATE CommunityApplications SET Status = 'Approved' WHERE ApplicationId = @Id",
                new SqlParameter("@Id", appId));

            MessageBox.Show("Community approved and created!", "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshAllTabs();
        }

        // Marks the selected community application rejected and refreshes the grids.
        private void RejectApplicationButton_Click(object sender, EventArgs e)
        {
            if (applicationsGrid.SelectedRows.Count == 0) return;
            DataRow r = (DataRow)applicationsGrid.SelectedRows[0].Tag;
            int appId = Convert.ToInt32(r["ApplicationId"]);

            DbHelper.ExecuteNonQuery(
                "UPDATE CommunityApplications SET Status = 'Rejected' WHERE ApplicationId = @Id",
                new SqlParameter("@Id", appId));
            RefreshAllTabs();
        }

        // Toggles the selected account between active and suspended states.
        private void ManageMemberButton_Click(object sender, EventArgs e)
        {
            if (membersGrid.SelectedRows.Count == 0) return;
            int userId = (int)membersGrid.SelectedRows[0].Tag;
            string current = membersGrid.SelectedRows[0].Cells["memberStatusColumn"].Value.ToString();
            string next = current == "Active" ? "Suspended" : "Active";

            DbHelper.ExecuteNonQuery("UPDATE Users SET Status = @Status WHERE UserId = @Id",
                new SqlParameter("@Status", next), new SqlParameter("@Id", userId));
            RefreshAllTabs();
        }

        // Marks the selected investment as reviewed and reloads the administrator data.
        private void ReviewInvestmentButton_Click(object sender, EventArgs e)
        {
            if (investmentsGrid.SelectedRows.Count == 0) return;
            int invId = (int)investmentsGrid.SelectedRows[0].Tag;

            DbHelper.ExecuteNonQuery(
                "UPDATE Investments SET Status = 'Reviewed' WHERE InvestmentId = @Id",
                new SqlParameter("@Id", invId));
            MessageBox.Show("Investment marked as Reviewed.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshAllTabs();
        }

        // Closes the administrator dashboard and returns to the previous form.
        private void BackButton_Click(object sender, EventArgs e) => Close();

        // Logs out by closing the administrator dashboard.
        private void LogOutButton_Click(object sender, EventArgs e) => Close();

        // Reserved designer handler; grid actions are handled by the dashboard buttons.
        private void investmentsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}