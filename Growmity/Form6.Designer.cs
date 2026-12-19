namespace Growmity
{
    partial class Form6
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.communityNameLabel = new System.Windows.Forms.Label();
            this.communityNameTextBox = new System.Windows.Forms.TextBox();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.categoryComboBox = new System.Windows.Forms.ComboBox();
            this.locationLabel = new System.Windows.Forms.Label();
            this.locationTextBox = new System.Windows.Forms.TextBox();
            this.startDateLabel = new System.Windows.Forms.Label();
            this.startDatePicker = new System.Windows.Forms.DateTimePicker();
            this.purposeLabel = new System.Windows.Forms.Label();
            this.purposeTextBox = new System.Windows.Forms.TextBox();
            this.activitiesLabel = new System.Windows.Forms.Label();
            this.activitiesTextBox = new System.Windows.Forms.TextBox();
            this.memberCapacityLabel = new System.Windows.Forms.Label();
            this.memberCapacityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.fundingGoalLabel = new System.Windows.Forms.Label();
            this.fundingGoalTextBox = new System.Windows.Forms.TextBox();
            this.contactEmailLabel = new System.Windows.Forms.Label();
            this.contactEmailTextBox = new System.Windows.Forms.TextBox();
            this.reviewNoteLabel = new System.Windows.Forms.Label();
            this.submitApplicationButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.memberCapacityNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.titleLabel.Location = new System.Drawing.Point(46, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(410, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Create a Community";
            this.titleLabel.Click += new System.EventHandler(this.titleLabel_Click);
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.descriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.descriptionLabel.Location = new System.Drawing.Point(54, 82);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(597, 23);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Tell us about your idea. Your application will be reviewed by an administrator.";
            this.descriptionLabel.Click += new System.EventHandler(this.descriptionLabel_Click);
            // 
            // communityNameLabel
            // 
            this.communityNameLabel.AutoSize = true;
            this.communityNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.communityNameLabel.Location = new System.Drawing.Point(54, 162);
            this.communityNameLabel.Name = "communityNameLabel";
            this.communityNameLabel.Size = new System.Drawing.Size(156, 23);
            this.communityNameLabel.TabIndex = 2;
            this.communityNameLabel.Text = "Community Name";
            // 
            // communityNameTextBox
            // 
            this.communityNameTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.communityNameTextBox.Location = new System.Drawing.Point(54, 188);
            this.communityNameTextBox.Name = "communityNameTextBox";
            this.communityNameTextBox.Size = new System.Drawing.Size(540, 30);
            this.communityNameTextBox.TabIndex = 0;
            // 
            // categoryLabel
            // 
            this.categoryLabel.AutoSize = true;
            this.categoryLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.categoryLabel.Location = new System.Drawing.Point(639, 162);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(84, 23);
            this.categoryLabel.TabIndex = 4;
            this.categoryLabel.Text = "Category";
            // 
            // categoryComboBox
            // 
            this.categoryComboBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.categoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categoryComboBox.FormattingEnabled = true;
            this.categoryComboBox.Items.AddRange(new object[] {
            "Community garden",
            "Local agriculture",
            "Sustainability",
            "Education",
            "Other"});
            this.categoryComboBox.Location = new System.Drawing.Point(643, 188);
            this.categoryComboBox.Name = "categoryComboBox";
            this.categoryComboBox.Size = new System.Drawing.Size(540, 31);
            this.categoryComboBox.TabIndex = 1;
            // 
            // locationLabel
            // 
            this.locationLabel.AutoSize = true;
            this.locationLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.locationLabel.Location = new System.Drawing.Point(54, 234);
            this.locationLabel.Name = "locationLabel";
            this.locationLabel.Size = new System.Drawing.Size(78, 23);
            this.locationLabel.TabIndex = 6;
            this.locationLabel.Text = "Location";
            this.locationLabel.Click += new System.EventHandler(this.locationLabel_Click);
            // 
            // locationTextBox
            // 
            this.locationTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.locationTextBox.Location = new System.Drawing.Point(54, 275);
            this.locationTextBox.Name = "locationTextBox";
            this.locationTextBox.Size = new System.Drawing.Size(540, 30);
            this.locationTextBox.TabIndex = 2;
            this.locationTextBox.TextChanged += new System.EventHandler(this.locationTextBox_TextChanged);
            // 
            // startDateLabel
            // 
            this.startDateLabel.AutoSize = true;
            this.startDateLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.startDateLabel.Location = new System.Drawing.Point(639, 234);
            this.startDateLabel.Name = "startDateLabel";
            this.startDateLabel.Size = new System.Drawing.Size(93, 23);
            this.startDateLabel.TabIndex = 8;
            this.startDateLabel.Text = "Start Date";
            // 
            // startDatePicker
            // 
            this.startDatePicker.CalendarMonthBackground = System.Drawing.SystemColors.MenuBar;
            this.startDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.startDatePicker.Location = new System.Drawing.Point(643, 272);
            this.startDatePicker.Name = "startDatePicker";
            this.startDatePicker.Size = new System.Drawing.Size(540, 30);
            this.startDatePicker.TabIndex = 3;
            // 
            // purposeLabel
            // 
            this.purposeLabel.AutoSize = true;
            this.purposeLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.purposeLabel.Location = new System.Drawing.Point(54, 335);
            this.purposeLabel.Name = "purposeLabel";
            this.purposeLabel.Size = new System.Drawing.Size(74, 23);
            this.purposeLabel.TabIndex = 10;
            this.purposeLabel.Text = "Purpose";
            // 
            // purposeTextBox
            // 
            this.purposeTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.purposeTextBox.Location = new System.Drawing.Point(54, 361);
            this.purposeTextBox.Multiline = true;
            this.purposeTextBox.Name = "purposeTextBox";
            this.purposeTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.purposeTextBox.Size = new System.Drawing.Size(540, 90);
            this.purposeTextBox.TabIndex = 4;
            this.purposeTextBox.TextChanged += new System.EventHandler(this.purposeTextBox_TextChanged);
            // 
            // activitiesLabel
            // 
            this.activitiesLabel.AutoSize = true;
            this.activitiesLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.activitiesLabel.Location = new System.Drawing.Point(639, 335);
            this.activitiesLabel.Name = "activitiesLabel";
            this.activitiesLabel.Size = new System.Drawing.Size(84, 23);
            this.activitiesLabel.TabIndex = 12;
            this.activitiesLabel.Text = "Activities";
            // 
            // activitiesTextBox
            // 
            this.activitiesTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.activitiesTextBox.Location = new System.Drawing.Point(643, 361);
            this.activitiesTextBox.Multiline = true;
            this.activitiesTextBox.Name = "activitiesTextBox";
            this.activitiesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.activitiesTextBox.Size = new System.Drawing.Size(540, 116);
            this.activitiesTextBox.TabIndex = 5;
            // 
            // memberCapacityLabel
            // 
            this.memberCapacityLabel.AutoSize = true;
            this.memberCapacityLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.memberCapacityLabel.Location = new System.Drawing.Point(50, 468);
            this.memberCapacityLabel.Name = "memberCapacityLabel";
            this.memberCapacityLabel.Size = new System.Drawing.Size(163, 23);
            this.memberCapacityLabel.TabIndex = 14;
            this.memberCapacityLabel.Text = "Expected Members";
            // 
            // memberCapacityNumericUpDown
            // 
            this.memberCapacityNumericUpDown.BackColor = System.Drawing.SystemColors.MenuBar;
            this.memberCapacityNumericUpDown.Location = new System.Drawing.Point(54, 494);
            this.memberCapacityNumericUpDown.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.memberCapacityNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.memberCapacityNumericUpDown.Name = "memberCapacityNumericUpDown";
            this.memberCapacityNumericUpDown.Size = new System.Drawing.Size(540, 30);
            this.memberCapacityNumericUpDown.TabIndex = 6;
            this.memberCapacityNumericUpDown.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // fundingGoalLabel
            // 
            this.fundingGoalLabel.AutoSize = true;
            this.fundingGoalLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.fundingGoalLabel.Location = new System.Drawing.Point(639, 516);
            this.fundingGoalLabel.Name = "fundingGoalLabel";
            this.fundingGoalLabel.Size = new System.Drawing.Size(117, 23);
            this.fundingGoalLabel.TabIndex = 16;
            this.fundingGoalLabel.Text = "Funding Goal";
            // 
            // fundingGoalTextBox
            // 
            this.fundingGoalTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.fundingGoalTextBox.Location = new System.Drawing.Point(643, 542);
            this.fundingGoalTextBox.Name = "fundingGoalTextBox";
            this.fundingGoalTextBox.Size = new System.Drawing.Size(540, 30);
            this.fundingGoalTextBox.TabIndex = 7;
            // 
            // contactEmailLabel
            // 
            this.contactEmailLabel.AutoSize = true;
            this.contactEmailLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.contactEmailLabel.Location = new System.Drawing.Point(51, 571);
            this.contactEmailLabel.Name = "contactEmailLabel";
            this.contactEmailLabel.Size = new System.Drawing.Size(121, 23);
            this.contactEmailLabel.TabIndex = 18;
            this.contactEmailLabel.Text = "Contact Email";
            // 
            // contactEmailTextBox
            // 
            this.contactEmailTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.contactEmailTextBox.Location = new System.Drawing.Point(54, 597);
            this.contactEmailTextBox.Name = "contactEmailTextBox";
            this.contactEmailTextBox.Size = new System.Drawing.Size(540, 30);
            this.contactEmailTextBox.TabIndex = 8;
            // 
            // reviewNoteLabel
            // 
            this.reviewNoteLabel.AutoSize = true;
            this.reviewNoteLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.reviewNoteLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.reviewNoteLabel.Location = new System.Drawing.Point(54, 643);
            this.reviewNoteLabel.Name = "reviewNoteLabel";
            this.reviewNoteLabel.Size = new System.Drawing.Size(633, 23);
            this.reviewNoteLabel.TabIndex = 20;
            this.reviewNoteLabel.Text = "Applications are subject to admin approval. Submitting is a visual demo only.";
            this.reviewNoteLabel.Click += new System.EventHandler(this.reviewNoteLabel_Click);
            // 
            // submitApplicationButton
            // 
            this.submitApplicationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.submitApplicationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.submitApplicationButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.submitApplicationButton.ForeColor = System.Drawing.Color.White;
            this.submitApplicationButton.Location = new System.Drawing.Point(54, 694);
            this.submitApplicationButton.Name = "submitApplicationButton";
            this.submitApplicationButton.Size = new System.Drawing.Size(285, 44);
            this.submitApplicationButton.TabIndex = 9;
            this.submitApplicationButton.Text = "Submit For Admin Review";
            this.submitApplicationButton.UseVisualStyleBackColor = false;
            this.submitApplicationButton.Click += new System.EventHandler(this.submitApplicationButton_Click);
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.backButton.Location = new System.Drawing.Point(1090, 38);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(115, 45);
            this.backButton.TabIndex = 10;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(237)))), ((int)(((byte)(145)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.submitApplicationButton);
            this.Controls.Add(this.reviewNoteLabel);
            this.Controls.Add(this.contactEmailTextBox);
            this.Controls.Add(this.contactEmailLabel);
            this.Controls.Add(this.fundingGoalTextBox);
            this.Controls.Add(this.fundingGoalLabel);
            this.Controls.Add(this.memberCapacityNumericUpDown);
            this.Controls.Add(this.memberCapacityLabel);
            this.Controls.Add(this.activitiesTextBox);
            this.Controls.Add(this.activitiesLabel);
            this.Controls.Add(this.purposeTextBox);
            this.Controls.Add(this.purposeLabel);
            this.Controls.Add(this.startDatePicker);
            this.Controls.Add(this.startDateLabel);
            this.Controls.Add(this.locationTextBox);
            this.Controls.Add(this.locationLabel);
            this.Controls.Add(this.categoryComboBox);
            this.Controls.Add(this.categoryLabel);
            this.Controls.Add(this.communityNameTextBox);
            this.Controls.Add(this.communityNameLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create community application";
            ((System.ComponentModel.ISupportInitialize)(this.memberCapacityNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label communityNameLabel;
        private System.Windows.Forms.TextBox communityNameTextBox;
        private System.Windows.Forms.Label categoryLabel;
        private System.Windows.Forms.ComboBox categoryComboBox;
        private System.Windows.Forms.Label locationLabel;
        private System.Windows.Forms.TextBox locationTextBox;
        private System.Windows.Forms.Label startDateLabel;
        private System.Windows.Forms.DateTimePicker startDatePicker;
        private System.Windows.Forms.Label purposeLabel;
        private System.Windows.Forms.TextBox purposeTextBox;
        private System.Windows.Forms.Label activitiesLabel;
        private System.Windows.Forms.TextBox activitiesTextBox;
        private System.Windows.Forms.Label memberCapacityLabel;
        private System.Windows.Forms.NumericUpDown memberCapacityNumericUpDown;
        private System.Windows.Forms.Label fundingGoalLabel;
        private System.Windows.Forms.TextBox fundingGoalTextBox;
        private System.Windows.Forms.Label contactEmailLabel;
        private System.Windows.Forms.TextBox contactEmailTextBox;
        private System.Windows.Forms.Label reviewNoteLabel;
        private System.Windows.Forms.Button submitApplicationButton;
        private System.Windows.Forms.Button backButton;
    }
}
