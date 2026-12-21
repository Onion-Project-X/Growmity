using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            signUpButton.Click += SignUpButton_Click;
        }

        private void emailLabel_Click(object sender, EventArgs e) { }

        private void SignUpButton_Click(object sender, EventArgs e)
        {
            string fullName = fullNameTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            DateTime dob = dateOfBirthPicker.Value.Date;
            string address = addressTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            string confirm = confirmPasswordTextBox.Text;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Full name, email, and password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Store the registration details as a new user and initialize the wallet balance to zero.
                string query = @"
                    INSERT INTO Users (FullName, Email, DateOfBirth, Address, PasswordHash, Role, WalletBalance)
                    VALUES (@FullName, @Email, @DOB, @Address, @Password, 'User', 0.00)";

                DbHelper.ExecuteNonQuery(query,
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@DOB", dob),
                    new SqlParameter("@Address", address),
                    new SqlParameter("@Password", password));

                MessageBox.Show("Account created! You can now sign in with your email.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("An account with this email already exists.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //private void fullNameTextBox_TextChanged(object sender, EventArgs e) { }
    }
    
}