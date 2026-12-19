namespace Growmity
{
    partial class Form10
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
            this.communityLabel = new System.Windows.Forms.Label();
            this.communityComboBox = new System.Windows.Forms.ComboBox();
            this.managerLabel = new System.Windows.Forms.Label();
            this.managerTextBox = new System.Windows.Forms.TextBox();
            this.reasonLabel = new System.Windows.Forms.Label();
            this.reasonTextBox = new System.Windows.Forms.TextBox();
            this.experienceLabel = new System.Windows.Forms.Label();
            this.experienceTextBox = new System.Windows.Forms.TextBox();
            this.submitApplicationButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(140, 30);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(524, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Apply to join a community";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(148, 116);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(592, 23);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Choose a community and provide details for the manager to review. UI only.";
            // 
            // communityLabel
            // 
            this.communityLabel.AutoSize = true;
            this.communityLabel.Location = new System.Drawing.Point(145, 139);
            this.communityLabel.Name = "communityLabel";
            this.communityLabel.Size = new System.Drawing.Size(99, 23);
            this.communityLabel.TabIndex = 2;
            this.communityLabel.Text = "Community";
            // 
            // communityComboBox
            // 
            this.communityComboBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.communityComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.communityComboBox.FormattingEnabled = true;
            this.communityComboBox.Location = new System.Drawing.Point(145, 179);
            this.communityComboBox.Name = "communityComboBox";
            this.communityComboBox.Size = new System.Drawing.Size(990, 31);
            this.communityComboBox.TabIndex = 0;
            // 
            // managerLabel
            // 
            this.managerLabel.AutoSize = true;
            this.managerLabel.Location = new System.Drawing.Point(145, 217);
            this.managerLabel.Name = "managerLabel";
            this.managerLabel.Size = new System.Drawing.Size(78, 23);
            this.managerLabel.TabIndex = 4;
            this.managerLabel.Text = "Manager";
            // 
            // managerTextBox
            // 
            this.managerTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.managerTextBox.Location = new System.Drawing.Point(145, 257);
            this.managerTextBox.Name = "managerTextBox";
            this.managerTextBox.Size = new System.Drawing.Size(990, 30);
            this.managerTextBox.TabIndex = 1;
            // 
            // reasonLabel
            // 
            this.reasonLabel.AutoSize = true;
            this.reasonLabel.Location = new System.Drawing.Point(145, 293);
            this.reasonLabel.Name = "reasonLabel";
            this.reasonLabel.Size = new System.Drawing.Size(208, 23);
            this.reasonLabel.TabIndex = 6;
            this.reasonLabel.Text = "Why join this community?";
            // 
            // reasonTextBox
            // 
            this.reasonTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.reasonTextBox.Location = new System.Drawing.Point(145, 333);
            this.reasonTextBox.Multiline = true;
            this.reasonTextBox.Name = "reasonTextBox";
            this.reasonTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.reasonTextBox.Size = new System.Drawing.Size(990, 115);
            this.reasonTextBox.TabIndex = 2;
            // 
            // experienceLabel
            // 
            this.experienceLabel.AutoSize = true;
            this.experienceLabel.Location = new System.Drawing.Point(138, 473);
            this.experienceLabel.Name = "experienceLabel";
            this.experienceLabel.Size = new System.Drawing.Size(222, 23);
            this.experienceLabel.TabIndex = 8;
            this.experienceLabel.Text = "Relevant experience or skills";
            // 
            // experienceTextBox
            // 
            this.experienceTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.experienceTextBox.Location = new System.Drawing.Point(145, 513);
            this.experienceTextBox.Multiline = true;
            this.experienceTextBox.Name = "experienceTextBox";
            this.experienceTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.experienceTextBox.Size = new System.Drawing.Size(990, 115);
            this.experienceTextBox.TabIndex = 3;
            // 
            // submitApplicationButton
            // 
            this.submitApplicationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.submitApplicationButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.submitApplicationButton.ForeColor = System.Drawing.SystemColors.Control;
            this.submitApplicationButton.Location = new System.Drawing.Point(145, 666);
            this.submitApplicationButton.Name = "submitApplicationButton";
            this.submitApplicationButton.Size = new System.Drawing.Size(240, 42);
            this.submitApplicationButton.TabIndex = 4;
            this.submitApplicationButton.Text = "Submit Join Application";
            this.submitApplicationButton.UseVisualStyleBackColor = false;
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.SystemColors.Control;
            this.backButton.Location = new System.Drawing.Point(1015, 37);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 46);
            this.backButton.TabIndex = 5;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // Form10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(190)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.submitApplicationButton);
            this.Controls.Add(this.experienceTextBox);
            this.Controls.Add(this.experienceLabel);
            this.Controls.Add(this.reasonTextBox);
            this.Controls.Add(this.reasonLabel);
            this.Controls.Add(this.managerTextBox);
            this.Controls.Add(this.managerLabel);
            this.Controls.Add(this.communityComboBox);
            this.Controls.Add(this.communityLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form10";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Apply to join a community";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label communityLabel;
        private System.Windows.Forms.ComboBox communityComboBox;
        private System.Windows.Forms.Label managerLabel;
        private System.Windows.Forms.TextBox managerTextBox;
        private System.Windows.Forms.Label reasonLabel;
        private System.Windows.Forms.TextBox reasonTextBox;
        private System.Windows.Forms.Label experienceLabel;
        private System.Windows.Forms.TextBox experienceTextBox;
        private System.Windows.Forms.Button submitApplicationButton;
        private System.Windows.Forms.Button backButton;
    }
}
