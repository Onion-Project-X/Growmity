namespace Growmity
{
    partial class Form8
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
            this.requestDateLabel = new System.Windows.Forms.Label();
            this.requestDateValueLabel = new System.Windows.Forms.Label();
            this.messageLabel = new System.Windows.Forms.Label();
            this.messageTextBox = new System.Windows.Forms.TextBox();
            this.reviewNotesLabel = new System.Windows.Forms.Label();
            this.reviewNotesTextBox = new System.Windows.Forms.TextBox();
            this.approveButton = new System.Windows.Forms.Button();
            this.declineButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(140, 30);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(481, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Review member request";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(144, 128);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(635, 23);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Review the request details below before choosing an action. No data is submitted." +
    "";
            // 
            // applicantLabel
            // 
            this.applicantLabel.AutoSize = true;
            this.applicantLabel.Location = new System.Drawing.Point(148, 176);
            this.applicantLabel.Name = "applicantLabel";
            this.applicantLabel.Size = new System.Drawing.Size(82, 23);
            this.applicantLabel.TabIndex = 2;
            this.applicantLabel.Text = "Applicant";
            // 
            // applicantValueLabel
            // 
            this.applicantValueLabel.AutoSize = true;
            this.applicantValueLabel.Location = new System.Drawing.Point(322, 176);
            this.applicantValueLabel.Name = "applicantValueLabel";
            this.applicantValueLabel.Size = new System.Drawing.Size(106, 23);
            this.applicantValueLabel.TabIndex = 3;
            this.applicantValueLabel.Text = "Not selected";
            // 
            // communityLabel
            // 
            this.communityLabel.AutoSize = true;
            this.communityLabel.Location = new System.Drawing.Point(144, 213);
            this.communityLabel.Name = "communityLabel";
            this.communityLabel.Size = new System.Drawing.Size(99, 23);
            this.communityLabel.TabIndex = 4;
            this.communityLabel.Text = "Community";
            // 
            // communityValueLabel
            // 
            this.communityValueLabel.AutoSize = true;
            this.communityValueLabel.Location = new System.Drawing.Point(322, 213);
            this.communityValueLabel.Name = "communityValueLabel";
            this.communityValueLabel.Size = new System.Drawing.Size(106, 23);
            this.communityValueLabel.TabIndex = 5;
            this.communityValueLabel.Text = "Not selected";
            // 
            // requestDateLabel
            // 
            this.requestDateLabel.AutoSize = true;
            this.requestDateLabel.Location = new System.Drawing.Point(145, 250);
            this.requestDateLabel.Name = "requestDateLabel";
            this.requestDateLabel.Size = new System.Drawing.Size(110, 23);
            this.requestDateLabel.TabIndex = 6;
            this.requestDateLabel.Text = "Request date";
            // 
            // requestDateValueLabel
            // 
            this.requestDateValueLabel.AutoSize = true;
            this.requestDateValueLabel.Location = new System.Drawing.Point(322, 250);
            this.requestDateValueLabel.Name = "requestDateValueLabel";
            this.requestDateValueLabel.Size = new System.Drawing.Size(106, 23);
            this.requestDateValueLabel.TabIndex = 7;
            this.requestDateValueLabel.Text = "Not selected";
            // 
            // messageLabel
            // 
            this.messageLabel.AutoSize = true;
            this.messageLabel.Location = new System.Drawing.Point(144, 287);
            this.messageLabel.Name = "messageLabel";
            this.messageLabel.Size = new System.Drawing.Size(76, 23);
            this.messageLabel.TabIndex = 8;
            this.messageLabel.Text = "Message";
            // 
            // messageTextBox
            // 
            this.messageTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.messageTextBox.Location = new System.Drawing.Point(142, 347);
            this.messageTextBox.Multiline = true;
            this.messageTextBox.Name = "messageTextBox";
            this.messageTextBox.ReadOnly = true;
            this.messageTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.messageTextBox.Size = new System.Drawing.Size(990, 110);
            this.messageTextBox.TabIndex = 9;
            // 
            // reviewNotesLabel
            // 
            this.reviewNotesLabel.AutoSize = true;
            this.reviewNotesLabel.Location = new System.Drawing.Point(144, 473);
            this.reviewNotesLabel.Name = "reviewNotesLabel";
            this.reviewNotesLabel.Size = new System.Drawing.Size(109, 23);
            this.reviewNotesLabel.TabIndex = 10;
            this.reviewNotesLabel.Text = "Review notes";
            // 
            // reviewNotesTextBox
            // 
            this.reviewNotesTextBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.reviewNotesTextBox.Location = new System.Drawing.Point(142, 524);
            this.reviewNotesTextBox.Multiline = true;
            this.reviewNotesTextBox.Name = "reviewNotesTextBox";
            this.reviewNotesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.reviewNotesTextBox.Size = new System.Drawing.Size(990, 100);
            this.reviewNotesTextBox.TabIndex = 0;
            // 
            // approveButton
            // 
            this.approveButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.approveButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.approveButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.approveButton.Location = new System.Drawing.Point(145, 658);
            this.approveButton.Name = "approveButton";
            this.approveButton.Size = new System.Drawing.Size(190, 42);
            this.approveButton.TabIndex = 1;
            this.approveButton.Text = "Approve Request";
            this.approveButton.UseVisualStyleBackColor = false;
            this.approveButton.Click += new System.EventHandler(this.ApproveButton_Click);
            // 
            // declineButton
            // 
            this.declineButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.declineButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.declineButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.declineButton.Location = new System.Drawing.Point(352, 658);
            this.declineButton.Name = "declineButton";
            this.declineButton.Size = new System.Drawing.Size(190, 42);
            this.declineButton.TabIndex = 2;
            this.declineButton.Text = "Decline Request";
            this.declineButton.UseVisualStyleBackColor = false;
            this.declineButton.Click += new System.EventHandler(this.DeclineButton_Click);
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.backButton.Location = new System.Drawing.Point(1015, 38);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 45);
            this.backButton.TabIndex = 3;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // Form8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(237)))), ((int)(((byte)(145)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.declineButton);
            this.Controls.Add(this.approveButton);
            this.Controls.Add(this.reviewNotesTextBox);
            this.Controls.Add(this.reviewNotesLabel);
            this.Controls.Add(this.messageTextBox);
            this.Controls.Add(this.messageLabel);
            this.Controls.Add(this.requestDateValueLabel);
            this.Controls.Add(this.requestDateLabel);
            this.Controls.Add(this.communityValueLabel);
            this.Controls.Add(this.communityLabel);
            this.Controls.Add(this.applicantValueLabel);
            this.Controls.Add(this.applicantLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form8";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Review member request";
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
        private System.Windows.Forms.Label requestDateLabel;
        private System.Windows.Forms.Label requestDateValueLabel;
        private System.Windows.Forms.Label messageLabel;
        private System.Windows.Forms.TextBox messageTextBox;
        private System.Windows.Forms.Label reviewNotesLabel;
        private System.Windows.Forms.TextBox reviewNotesTextBox;
        private System.Windows.Forms.Button approveButton;
        private System.Windows.Forms.Button declineButton;
        private System.Windows.Forms.Button backButton;
    }
}
