namespace Growmity
{
    partial class Form12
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
            this.applicantLabel = new System.Windows.Forms.Label();
            this.applicantValueLabel = new System.Windows.Forms.Label();
            this.communityLabel = new System.Windows.Forms.Label();
            this.communityValueLabel = new System.Windows.Forms.Label();
            this.reviewNotesLabel = new System.Windows.Forms.Label();
            this.reviewNotesTextBox = new System.Windows.Forms.TextBox();
            this.declineReasonLabel = new System.Windows.Forms.Label();
            this.declineReasonTextBox = new System.Windows.Forms.TextBox();
            this.confirmDeclineButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(140, 30);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(316, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Decline request";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(148, 116);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(479, 23);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Review the request and enter a reason. No data will be saved.";
            // 
            // applicantLabel
            // 
            this.applicantLabel.AutoSize = true;
            this.applicantLabel.Location = new System.Drawing.Point(148, 163);
            this.applicantLabel.Name = "applicantLabel";
            this.applicantLabel.Size = new System.Drawing.Size(82, 23);
            this.applicantLabel.TabIndex = 2;
            this.applicantLabel.Text = "Applicant";
            // 
            // applicantValueLabel
            // 
            this.applicantValueLabel.AutoSize = true;
            this.applicantValueLabel.Location = new System.Drawing.Point(330, 163);
            this.applicantValueLabel.Name = "applicantValueLabel";
            this.applicantValueLabel.Size = new System.Drawing.Size(106, 23);
            this.applicantValueLabel.TabIndex = 3;
            this.applicantValueLabel.Text = "Not selected";
            // 
            // communityLabel
            // 
            this.communityLabel.AutoSize = true;
            this.communityLabel.Location = new System.Drawing.Point(145, 218);
            this.communityLabel.Name = "communityLabel";
            this.communityLabel.Size = new System.Drawing.Size(99, 23);
            this.communityLabel.TabIndex = 4;
            this.communityLabel.Text = "Community";
            this.communityLabel.Click += new System.EventHandler(this.communityLabel_Click);
            // 
            // communityValueLabel
            // 
            this.communityValueLabel.AutoSize = true;
            this.communityValueLabel.Location = new System.Drawing.Point(330, 218);
            this.communityValueLabel.Name = "communityValueLabel";
            this.communityValueLabel.Size = new System.Drawing.Size(106, 23);
            this.communityValueLabel.TabIndex = 5;
            this.communityValueLabel.Text = "Not selected";
            // 
            // reviewNotesLabel
            // 
            this.reviewNotesLabel.AutoSize = true;
            this.reviewNotesLabel.Location = new System.Drawing.Point(148, 255);
            this.reviewNotesLabel.Name = "reviewNotesLabel";
            this.reviewNotesLabel.Size = new System.Drawing.Size(109, 23);
            this.reviewNotesLabel.TabIndex = 6;
            this.reviewNotesLabel.Text = "Review notes";
            // 
            // reviewNotesTextBox
            // 
            this.reviewNotesTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.reviewNotesTextBox.Location = new System.Drawing.Point(145, 306);
            this.reviewNotesTextBox.Multiline = true;
            this.reviewNotesTextBox.Name = "reviewNotesTextBox";
            this.reviewNotesTextBox.ReadOnly = true;
            this.reviewNotesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.reviewNotesTextBox.Size = new System.Drawing.Size(990, 135);
            this.reviewNotesTextBox.TabIndex = 7;
            // 
            // declineReasonLabel
            // 
            this.declineReasonLabel.AutoSize = true;
            this.declineReasonLabel.Location = new System.Drawing.Point(148, 444);
            this.declineReasonLabel.Name = "declineReasonLabel";
            this.declineReasonLabel.Size = new System.Drawing.Size(165, 23);
            this.declineReasonLabel.TabIndex = 8;
            this.declineReasonLabel.Text = "Reason for declining";
            // 
            // declineReasonTextBox
            // 
            this.declineReasonTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.declineReasonTextBox.Location = new System.Drawing.Point(145, 506);
            this.declineReasonTextBox.Multiline = true;
            this.declineReasonTextBox.Name = "declineReasonTextBox";
            this.declineReasonTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.declineReasonTextBox.Size = new System.Drawing.Size(990, 135);
            this.declineReasonTextBox.TabIndex = 0;
            // 
            // confirmDeclineButton
            // 
            this.confirmDeclineButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.confirmDeclineButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.confirmDeclineButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.confirmDeclineButton.Location = new System.Drawing.Point(145, 661);
            this.confirmDeclineButton.Name = "confirmDeclineButton";
            this.confirmDeclineButton.Size = new System.Drawing.Size(220, 46);
            this.confirmDeclineButton.TabIndex = 1;
            this.confirmDeclineButton.Text = "Confirm Decline";
            this.confirmDeclineButton.UseVisualStyleBackColor = false;
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.backButton.Location = new System.Drawing.Point(1015, 38);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 47);
            this.backButton.TabIndex = 2;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // Form12
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(190)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.confirmDeclineButton);
            this.Controls.Add(this.declineReasonTextBox);
            this.Controls.Add(this.declineReasonLabel);
            this.Controls.Add(this.reviewNotesTextBox);
            this.Controls.Add(this.reviewNotesLabel);
            this.Controls.Add(this.communityValueLabel);
            this.Controls.Add(this.communityLabel);
            this.Controls.Add(this.applicantValueLabel);
            this.Controls.Add(this.applicantLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form12";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Decline request";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label applicantLabel;
        private System.Windows.Forms.Label applicantValueLabel;
        private System.Windows.Forms.Label communityLabel;
        private System.Windows.Forms.Label communityValueLabel;
        private System.Windows.Forms.Label reviewNotesLabel;
        private System.Windows.Forms.TextBox reviewNotesTextBox;
        private System.Windows.Forms.Label declineReasonLabel;
        private System.Windows.Forms.TextBox declineReasonTextBox;
        private System.Windows.Forms.Button confirmDeclineButton;
        private System.Windows.Forms.Button backButton;
    }
}
