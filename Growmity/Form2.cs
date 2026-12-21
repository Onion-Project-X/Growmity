using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form2 : Form
    {
        // Builds the registration form and connects its submit button to account creation.
        public Form2()
        {
            InitializeComponent();
            signUpButton.Click += SignUpButton_Click;
        }

        // Reserved designer handler for the email label.
        private void emailLabel_Click(object sender, EventArgs e) { }

        // Validates registration details and inserts a new user account into the database.
        private void SignUpButton_Click(object sender, EventArgs e)
        {
            // Read the entered identity, contact, and password values from the form.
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
                // Create new registrations as regular users with an initial zero wallet balance.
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

        // Closes registration without creating an account.
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //private void fullNameTextBox_TextChanged(object sender, EventArgs e) { }
    }
    
}