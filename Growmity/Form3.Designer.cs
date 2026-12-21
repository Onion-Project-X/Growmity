namespace Growmity
{
    partial class Form3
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
            this.dashboardTitleLabel = new System.Windows.Forms.Label();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.logoutButton = new System.Windows.Forms.Button();
            this.walletGroupBox = new System.Windows.Forms.GroupBox();
            this.balanceLabel = new System.Windows.Forms.Label();
            this.addMoneyButton = new System.Windows.Forms.Button();
            this.investmentGroupBox = new System.Windows.Forms.GroupBox();
            this.investedAmountLabel = new System.Windows.Forms.Label();
            this.investmentEmptyLabel = new System.Windows.Forms.Label();
            this.communityGroupBox = new System.Windows.Forms.GroupBox();
            this.communityDescriptionLabel = new System.Windows.Forms.Label();
            this.joinCommunityButton = new System.Windows.Forms.Button();
            this.myCommunitiesButton = new System.Windows.Forms.Button();
            this.createCommunityButton = new System.Windows.Forms.Button();
            this.manageCommunityMoneyButton = new System.Windows.Forms.Button();
            this.walletGroupBox.SuspendLayout();
            this.investmentGroupBox.SuspendLayout();
            this.communityGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // dashboardTitleLabel
            // 
            this.dashboardTitleLabel.AutoSize = true;
            this.dashboardTitleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.dashboardTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.dashboardTitleLabel.Location = new System.Drawing.Point(21, 9);
            this.dashboardTitleLabel.Name = "dashboardTitleLabel";
            this.dashboardTitleLabel.Size = new System.Drawing.Size(421, 54);
            this.dashboardTitleLabel.TabIndex = 0;
            this.dashboardTitleLabel.Text = "Growmity dashboard";
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.welcomeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.welcomeLabel.Location = new System.Drawing.Point(47, 80);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(256, 25);
            this.welcomeLabel.TabIndex = 1;
            this.welcomeLabel.Text = "Welcome to your grow space";
            // 
            // logoutButton
            // 
            this.logoutButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.logoutButton.Location = new System.Drawing.Point(1100, 28);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(125, 40);
            this.logoutButton.TabIndex = 5;
            this.logoutButton.Text = "Log Out";
            this.logoutButton.UseVisualStyleBackColor = true;
            this.logoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            // 
            // walletGroupBox
            // 
            this.walletGroupBox.Controls.Add(this.balanceLabel);
            this.walletGroupBox.Controls.Add(this.addMoneyButton);
            this.walletGroupBox.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.walletGroupBox.Location = new System.Drawing.Point(48, 125);
            this.walletGroupBox.Name = "walletGroupBox";
            this.walletGroupBox.Size = new System.Drawing.Size(350, 185);
            this.walletGroupBox.TabIndex = 2;
            this.walletGroupBox.TabStop = false;
            this.walletGroupBox.Text = "Your Wallet";
            // 
            // balanceLabel
            // 
            this.balanceLabel.AutoSize = true;
            this.balanceLabel.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.balanceLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.balanceLabel.Location = new System.Drawing.Point(22, 43);
            this.balanceLabel.Name = "balanceLabel";
            this.balanceLabel.Size = new System.Drawing.Size(121, 52);
            this.balanceLabel.TabIndex = 0;
            this.balanceLabel.Text = "$0.00";
            this.balanceLabel.Click += new System.EventHandler(this.balanceLabel_Click);
            // 
            // addMoneyButton
            // 
            this.addMoneyButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.addMoneyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addMoneyButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.addMoneyButton.ForeColor = System.Drawing.Color.White;
            this.addMoneyButton.Location = new System.Drawing.Point(6, 130);
            this.addMoneyButton.Name = "addMoneyButton";
            this.addMoneyButton.Size = new System.Drawing.Size(338, 49);
            this.addMoneyButton.TabIndex = 1;
            this.addMoneyButton.Text = "Add Money";
            this.addMoneyButton.UseVisualStyleBackColor = false;
            // 
            // investmentGroupBox
            // 
            this.investmentGroupBox.Controls.Add(this.investedAmountLabel);
            this.investmentGroupBox.Controls.Add(this.investmentEmptyLabel);
            this.investmentGroupBox.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.investmentGroupBox.Location = new System.Drawing.Point(425, 125);
            this.investmentGroupBox.Name = "investmentGroupBox";
            this.investmentGroupBox.Size = new System.Drawing.Size(800, 185);
            this.investmentGroupBox.TabIndex = 3;
            this.investmentGroupBox.TabStop = false;
            this.investmentGroupBox.Text = "Your Investments";
            this.investmentGroupBox.Enter += new System.EventHandler(this.investmentGroupBox_Enter);
            // 
            // investedAmountLabel
            // 
            this.investedAmountLabel.AutoSize = true;
            this.investedAmountLabel.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.investedAmountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.investedAmountLabel.Location = new System.Drawing.Point(25, 43);
            this.investedAmountLabel.Name = "investedAmountLabel";
            this.investedAmountLabel.Size = new System.Drawing.Size(121, 52);
            this.investedAmountLabel.TabIndex = 0;
            this.investedAmountLabel.Text = "$0.00";
            // 
            // investmentEmptyLabel
            // 
            this.investmentEmptyLabel.AutoSize = true;
            this.investmentEmptyLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.investmentEmptyLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.investmentEmptyLabel.Location = new System.Drawing.Point(29, 112);
            this.investmentEmptyLabel.Name = "investmentEmptyLabel";
            this.investmentEmptyLabel.Size = new System.Drawing.Size(361, 23);
            this.investmentEmptyLabel.TabIndex = 1;
            this.investmentEmptyLabel.Text = "Your community investments will appear here.";
            // 
            // communityGroupBox
            // 
            this.communityGroupBox.Controls.Add(this.manageCommunityMoneyButton);
            this.communityGroupBox.Controls.Add(this.communityDescriptionLabel);
            this.communityGroupBox.Controls.Add(this.joinCommunityButton);
            this.communityGroupBox.Controls.Add(this.myCommunitiesButton);
            this.communityGroupBox.Controls.Add(this.createCommunityButton);
            this.communityGroupBox.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.communityGroupBox.Location = new System.Drawing.Point(48, 340);
            this.communityGroupBox.Name = "communityGroupBox";
            this.communityGroupBox.Size = new System.Drawing.Size(1177, 355);
            this.communityGroupBox.TabIndex = 4;
            this.communityGroupBox.TabStop = false;
            this.communityGroupBox.Text = "Communities";
            // 
            // communityDescriptionLabel
            // 
            this.communityDescriptionLabel.AutoSize = true;
            this.communityDescriptionLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.communityDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.communityDescriptionLabel.Location = new System.Drawing.Point(35, 57);
            this.communityDescriptionLabel.Name = "communityDescriptionLabel";
            this.communityDescriptionLabel.Size = new System.Drawing.Size(359, 28);
            this.communityDescriptionLabel.TabIndex = 0;
            this.communityDescriptionLabel.Text = "Find a community or manage your own.";
            // 
            // joinCommunityButton
            // 
            this.joinCommunityButton.Location = new System.Drawing.Point(30, 120);
            this.joinCommunityButton.Name = "joinCommunityButton";
            this.joinCommunityButton.Size = new System.Drawing.Size(260, 70);
            this.joinCommunityButton.TabIndex = 0;
            this.joinCommunityButton.Text = "Join Community";
            this.joinCommunityButton.UseVisualStyleBackColor = true;
            this.joinCommunityButton.Click += new System.EventHandler(this.JoinCommunityButton_Click);
            // 
            // myCommunitiesButton
            // 
            this.myCommunitiesButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.myCommunitiesButton.Location = new System.Drawing.Point(315, 120);
            this.myCommunitiesButton.Name = "myCommunitiesButton";
            this.myCommunitiesButton.Size = new System.Drawing.Size(260, 70);
            this.myCommunitiesButton.TabIndex = 1;
            this.myCommunitiesButton.Text = "My Communities";
            this.myCommunitiesButton.UseVisualStyleBackColor = true;
            this.myCommunitiesButton.Click += new System.EventHandler(this.MyCommunitiesButton_Click);
            // 
            // createCommunityButton
            // 
            this.createCommunityButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.createCommunityButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createCommunityButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.createCommunityButton.ForeColor = System.Drawing.Color.White;
            this.createCommunityButton.Location = new System.Drawing.Point(600, 120);
            this.createCommunityButton.Name = "createCommunityButton";
            this.createCommunityButton.Size = new System.Drawing.Size(260, 70);
            this.createCommunityButton.TabIndex = 2;
            this.createCommunityButton.Text = "Create Community";
            this.createCommunityButton.UseVisualStyleBackColor = false;
            this.createCommunityButton.Click += new System.EventHandler(this.CreateCommunityButton_Click);
            // 
            // manageCommunityMoneyButton
            // 
            this.manageCommunityMoneyButton.BackColor = System.Drawing.Color.FromArgb(65, 105, 78);
            this.manageCommunityMoneyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageCommunityMoneyButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.manageCommunityMoneyButton.ForeColor = System.Drawing.Color.White;
            this.manageCommunityMoneyButton.Location = new System.Drawing.Point(885, 120);
            this.manageCommunityMoneyButton.Name = "manageCommunityMoneyButton";
            this.manageCommunityMoneyButton.Size = new System.Drawing.Size(260, 70);
            this.manageCommunityMoneyButton.TabIndex = 3;
            this.manageCommunityMoneyButton.Text = "Add / remove investment";
            this.manageCommunityMoneyButton.UseVisualStyleBackColor = false;
            this.manageCommunityMoneyButton.Click += new System.EventHandler(this.ManageCommunityMoneyButton_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(237)))), ((int)(((byte)(145)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.logoutButton);
            this.Controls.Add(this.communityGroupBox);
            this.Controls.Add(this.investmentGroupBox);
            this.Controls.Add(this.walletGroupBox);
            this.Controls.Add(this.welcomeLabel);
            this.Controls.Add(this.dashboardTitleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Growmity dashboard";
            this.walletGroupBox.ResumeLayout(false);
            this.walletGroupBox.PerformLayout();
            this.investmentGroupBox.ResumeLayout(false);
            this.investmentGroupBox.PerformLayout();
            this.communityGroupBox.ResumeLayout(false);
            this.communityGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label dashboardTitleLabel;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.GroupBox walletGroupBox;
        private System.Windows.Forms.Label balanceLabel;
        private System.Windows.Forms.Button addMoneyButton;
        private System.Windows.Forms.GroupBox investmentGroupBox;
        private System.Windows.Forms.Label investedAmountLabel;
        private System.Windows.Forms.Label investmentEmptyLabel;
        private System.Windows.Forms.GroupBox communityGroupBox;
        private System.Windows.Forms.Label communityDescriptionLabel;
        private System.Windows.Forms.Button joinCommunityButton;
        private System.Windows.Forms.Button myCommunitiesButton;
        private System.Windows.Forms.Button createCommunityButton;
        private System.Windows.Forms.Button manageCommunityMoneyButton;
    }
}