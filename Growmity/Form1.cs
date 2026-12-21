using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form1 : Form
    {
        // Initializes the sign-in screen, default role, and visual styling.
        public Form1()
        {
            InitializeComponent();
           
            label1.BackColor = Color.Transparent;
            label2.BackColor = Color.Transparent;
            radioButton1.Checked = true;
            StyleUI();
        }

        // Reserved load handler; initialization is performed in the constructor.
        private void Form1_Load(object sender, EventArgs e) { }
        // Reserved designer handler; no extra work is needed when the login ID changes.
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        // Reserved designer handler for the password label.
        private void label2_Click(object sender, EventArgs e) { }
        // Reserved designer handler; sign-in uses SignInButton_Click instead.
        private void button1_Click(object sender, EventArgs e) { }
        // Reserved designer handler; role appearance is refreshed by StyleUI.
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }

        // Validates credentials, loads the account into the session, and opens the role-specific dashboard.
        private void SignInButton_Click(object sender, EventArgs e)
        {
            // Collect the selected role and trimmed sign-in values before querying the account.
            string role = radioButton1.Checked ? "User"
                        : radioButton2.Checked ? "Manager"
                        : radioButton3.Checked ? "Admin" : "";

            string loginInput = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(loginInput) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please select a role and enter your ID/Email and password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Match either the account email or numeric user ID, along with password and role.
                string query = @"
                    SELECT UserId, FullName, Email, Role, Status
                    FROM Users
                    WHERE (Email = @Input OR CAST(UserId AS NVARCHAR(20)) = @Input)
                      AND PasswordHash = @Password
                      AND Role = @Role";

                DataTable dt = DbHelper.ExecuteQuery(query,
                    new SqlParameter("@Input", loginInput),
                    new SqlParameter("@Password", password),
                    new SqlParameter("@Role", role));

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Invalid credentials or wrong role selected.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow row = dt.Rows[0];
                if (row["Status"].ToString() != "Active")
                {
                    MessageBox.Show("Your account is currently " + row["Status"] + ".", "Account Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Keep the authenticated user's identity available to the rest of the application.
                Session.UserId = Convert.ToInt32(row["UserId"]);
                Session.FullName = row["FullName"].ToString();
                Session.Email = row["Email"].ToString();
                Session.Role = row["Role"].ToString();

                // Select the dashboard that corresponds to the authenticated role.
                Form next;
                if (role == "User") next = new Form3();
                else if (role == "Manager") next = new Form7();
                else next = new Form13();

                // Keep the sign-in form hidden while the dashboard is open, then restore it after cleanup.
                this.Hide();
                try
                {
                    next.ShowDialog();
                }
                finally
                {
                    next.Dispose();
                    Session.Clear();
                    textBox2.Clear();
                    this.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Opens account registration modally and returns to the sign-in screen afterward.
        private void SignUpButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var signUpForm = new Form2()) signUpForm.ShowDialog();
            this.Show();

        }

        // Empty designer-generated load event retained for compatibility with the form designer.
        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        // Reserved designer handler; password changes need no additional processing.
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        // Toggles whether the password textbox masks the entered password.
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) { textBox2.UseSystemPasswordChar = false; }
            else { textBox2.UseSystemPasswordChar = true; }
        }

        // Reserved designer handler; role selector colors are managed by UpdateRoleColors.
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        // Shared palette used by the sign-in screen's controls.
        static readonly Color Maroon = Color.FromArgb(109, 31, 53);
        static readonly Color MaroonHover = Color.FromArgb(140, 40, 68);

        // Applies consistent fonts, colors, button states, and role-selector styling.
        void StyleUI()
        {
            // card (semi-transparent over the illustration)
            loginCard.BackColor = Color.Transparent;

            

            // role selector
            foreach (var rb in new[] { radioButton1, radioButton2, radioButton3 })
            {
                rb.Appearance = Appearance.Button;
                rb.FlatStyle = FlatStyle.Flat;
                rb.FlatAppearance.BorderColor = Maroon;
                rb.TextAlign = ContentAlignment.MiddleCenter;
                rb.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                rb.Cursor = Cursors.Hand;
                rb.CheckedChanged += (s, e) => UpdateRoleColors();
            }
            UpdateRoleColors();

            // labels
            foreach (var lb in new[] { label1, label2 })
            {
                lb.BackColor = Color.Transparent;
                lb.ForeColor = Maroon;
                lb.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            // textboxes
            foreach (var tb in new[] { textBox1, textBox2 })
            {
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = new Font("Segoe UI", 11);
            }

            checkBox1.BackColor = Color.Transparent;
            checkBox1.ForeColor = Maroon;

            // buttons
            StyleButton(button4, true);
            StyleButton(button5, false);
        }

        // Highlights the currently selected account role and de-emphasizes the others.
        void UpdateRoleColors()
        {
            foreach (var rb in new[] { radioButton1, radioButton2, radioButton3 })
            {
                rb.BackColor = rb.Checked ? Maroon : Color.White;
                rb.ForeColor = rb.Checked ? Color.White : Maroon;
            }
        }

        // Applies primary or secondary button colors and hover behavior.
        void StyleButton(Button b, bool primary)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            b.FlatAppearance.BorderColor = Maroon;
            b.FlatAppearance.BorderSize = primary ? 0 : 2;

            Color normalBack = primary ? Maroon : Color.White;
            Color hoverBack = primary ? MaroonHover : Color.FromArgb(245, 230, 235);
            b.BackColor = normalBack;
            b.ForeColor = primary ? Color.White : Maroon;
            b.MouseEnter += (s, e) => b.BackColor = hoverBack;
            b.MouseLeave += (s, e) => b.BackColor = normalBack;
        }
    }
}