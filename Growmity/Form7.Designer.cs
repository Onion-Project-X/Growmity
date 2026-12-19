namespace Growmity
{
    partial class Form7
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
            this.backButton = new System.Windows.Forms.Button();
            this.logOutButton = new System.Windows.Forms.Button();
            this.reviewRequestsButton = new System.Windows.Forms.Button();
            this.managedCommunitiesButton = new System.Windows.Forms.Button();
            this.investButton = new System.Windows.Forms.Button();
            this.applyCommunityButton = new System.Windows.Forms.Button();
            this.membershipsButton = new System.Windows.Forms.Button();
            this.managerTabControl = new System.Windows.Forms.TabControl();
            this.memberRequestsTabPage = new System.Windows.Forms.TabPage();
            this.memberRequestsGrid = new System.Windows.Forms.DataGridView();
            this.memberNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.requestCommunityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memberRequestDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memberRequestStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.approveMemberButton = new System.Windows.Forms.Button();
            this.declineMemberButton = new System.Windows.Forms.Button();
            this.managedCommunitiesTabPage = new System.Windows.Forms.TabPage();
            this.managedCommunitiesGrid = new System.Windows.Forms.DataGridView();
            this.managedCommunityNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memberCountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.managedInvestmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.managedProfitColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.investInManagedCommunityButton = new System.Windows.Forms.Button();
            this.joinRequestsTabPage = new System.Windows.Forms.TabPage();
            this.joinRequestsGrid = new System.Windows.Forms.DataGridView();
            this.appliedCommunityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.communityManagerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applyToJoinButton = new System.Windows.Forms.Button();
            this.myMembershipsTabPage = new System.Windows.Forms.TabPage();
            this.myMembershipsGrid = new System.Windows.Forms.DataGridView();
            this.memberCommunityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.myRoleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.joinedDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.membershipStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.managerTabControl.SuspendLayout();
            this.memberRequestsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memberRequestsGrid)).BeginInit();
            this.managedCommunitiesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.managedCommunitiesGrid)).BeginInit();
            this.joinRequestsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.joinRequestsGrid)).BeginInit();
            this.myMembershipsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.myMembershipsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.titleLabel.Location = new System.Drawing.Point(38, 22);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(404, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Manager dashboard";
            // 
            // backButton
            // 
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.Location = new System.Drawing.Point(970, 27);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 52);
            this.backButton.TabIndex = 1;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // logOutButton
            // 
            this.logOutButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.logOutButton.Location = new System.Drawing.Point(1110, 27);
            this.logOutButton.Name = "logOutButton";
            this.logOutButton.Size = new System.Drawing.Size(120, 52);
            this.logOutButton.TabIndex = 7;
            this.logOutButton.Text = "Log Out";
            this.logOutButton.UseVisualStyleBackColor = true;
            this.logOutButton.Click += new System.EventHandler(this.LogOutButton_Click);
            // 
            // reviewRequestsButton
            // 
            this.reviewRequestsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(54)))));
            this.reviewRequestsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reviewRequestsButton.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.reviewRequestsButton.ForeColor = System.Drawing.Color.White;
            this.reviewRequestsButton.Location = new System.Drawing.Point(185, 190);
            this.reviewRequestsButton.Name = "reviewRequestsButton";
            this.reviewRequestsButton.Size = new System.Drawing.Size(400, 100);
            this.reviewRequestsButton.TabIndex = 2;
            this.reviewRequestsButton.Text = "Review Member Requests";
            this.reviewRequestsButton.UseVisualStyleBackColor = false;
            this.reviewRequestsButton.Click += new System.EventHandler(this.ReviewMemberRequestButton_Click);
            // 
            // managedCommunitiesButton
            // 
            this.managedCommunitiesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(54)))));
            this.managedCommunitiesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.managedCommunitiesButton.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.managedCommunitiesButton.ForeColor = System.Drawing.Color.White;
            this.managedCommunitiesButton.Location = new System.Drawing.Point(695, 190);
            this.managedCommunitiesButton.Name = "managedCommunitiesButton";
            this.managedCommunitiesButton.Size = new System.Drawing.Size(400, 100);
            this.managedCommunitiesButton.TabIndex = 3;
            this.managedCommunitiesButton.Text = "Communities I Manage";
            this.managedCommunitiesButton.UseVisualStyleBackColor = false;
            this.managedCommunitiesButton.Click += new System.EventHandler(this.ManagedCommunitiesButton_Click);
            // 
            // investButton
            // 
            this.investButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(54)))));
            this.investButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.investButton.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.investButton.ForeColor = System.Drawing.Color.White;
            this.investButton.Location = new System.Drawing.Point(185, 340);
            this.investButton.Name = "investButton";
            this.investButton.Size = new System.Drawing.Size(400, 100);
            this.investButton.TabIndex = 4;
            this.investButton.Text = "Invest In A Managed Community";
            this.investButton.UseVisualStyleBackColor = false;
            this.investButton.Click += new System.EventHandler(this.InvestInManagedCommunityButton_Click);
            // 
            // applyCommunityButton
            // 
            this.applyCommunityButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(54)))));
            this.applyCommunityButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.applyCommunityButton.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.applyCommunityButton.ForeColor = System.Drawing.Color.White;
            this.applyCommunityButton.Location = new System.Drawing.Point(695, 340);
            this.applyCommunityButton.Name = "applyCommunityButton";
            this.applyCommunityButton.Size = new System.Drawing.Size(400, 100);
            this.applyCommunityButton.TabIndex = 5;
            this.applyCommunityButton.Text = "Apply To Join A Community";
            this.applyCommunityButton.UseVisualStyleBackColor = false;
            this.applyCommunityButton.Click += new System.EventHandler(this.ApplyToJoinButton_Click);
            // 
            // membershipsButton
            // 
            this.membershipsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(54)))));
            this.membershipsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.membershipsButton.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.membershipsButton.ForeColor = System.Drawing.Color.White;
            this.membershipsButton.Location = new System.Drawing.Point(440, 490);
            this.membershipsButton.Name = "membershipsButton";
            this.membershipsButton.Size = new System.Drawing.Size(400, 100);
            this.membershipsButton.TabIndex = 6;
            this.membershipsButton.Text = "Communities I Have Joined";
            this.membershipsButton.UseVisualStyleBackColor = false;
            this.membershipsButton.Click += new System.EventHandler(this.MembershipsButton_Click);
            // 
            // managerTabControl
            // 
            this.managerTabControl.Controls.Add(this.memberRequestsTabPage);
            this.managerTabControl.Controls.Add(this.managedCommunitiesTabPage);
            this.managerTabControl.Controls.Add(this.joinRequestsTabPage);
            this.managerTabControl.Controls.Add(this.myMembershipsTabPage);
            this.managerTabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.managerTabControl.Location = new System.Drawing.Point(43, 91);
            this.managerTabControl.Name = "managerTabControl";
            this.managerTabControl.SelectedIndex = 0;
            this.managerTabControl.Size = new System.Drawing.Size(1187, 620);
            this.managerTabControl.TabIndex = 2;
            // 
            // memberRequestsTabPage
            // 
            this.memberRequestsTabPage.Controls.Add(this.memberRequestsGrid);
            this.memberRequestsTabPage.Controls.Add(this.approveMemberButton);
            this.memberRequestsTabPage.Controls.Add(this.declineMemberButton);
            this.memberRequestsTabPage.Location = new System.Drawing.Point(8, 51);
            this.memberRequestsTabPage.Name = "memberRequestsTabPage";
            this.memberRequestsTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.memberRequestsTabPage.Size = new System.Drawing.Size(1171, 561);
            this.memberRequestsTabPage.TabIndex = 0;
            this.memberRequestsTabPage.Text = "Member requests";
            this.memberRequestsTabPage.UseVisualStyleBackColor = true;
            // 
            // memberRequestsGrid
            // 
            this.memberRequestsGrid.AllowUserToAddRows = false;
            this.memberRequestsGrid.AllowUserToDeleteRows = false;
            this.memberRequestsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.memberRequestsGrid.BackgroundColor = System.Drawing.Color.White;
            this.memberRequestsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.memberRequestsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.memberNameColumn,
            this.requestCommunityColumn,
            this.memberRequestDateColumn,
            this.memberRequestStatusColumn});
            this.memberRequestsGrid.Location = new System.Drawing.Point(20, 20);
            this.memberRequestsGrid.MultiSelect = false;
            this.memberRequestsGrid.Name = "memberRequestsGrid";
            this.memberRequestsGrid.ReadOnly = true;
            this.memberRequestsGrid.RowHeadersVisible = false;
            this.memberRequestsGrid.RowHeadersWidth = 82;
            this.memberRequestsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.memberRequestsGrid.Size = new System.Drawing.Size(1135, 430);
            this.memberRequestsGrid.TabIndex = 0;
            // 
            // memberNameColumn
            // 
            this.memberNameColumn.HeaderText = "Applicant";
            this.memberNameColumn.MinimumWidth = 10;
            this.memberNameColumn.Name = "memberNameColumn";
            this.memberNameColumn.ReadOnly = true;
            // 
            // requestCommunityColumn
            // 
            this.requestCommunityColumn.HeaderText = "Community";
            this.requestCommunityColumn.MinimumWidth = 10;
            this.requestCommunityColumn.Name = "requestCommunityColumn";
            this.requestCommunityColumn.ReadOnly = true;
            // 
            // memberRequestDateColumn
            // 
            this.memberRequestDateColumn.HeaderText = "Request date";
            this.memberRequestDateColumn.MinimumWidth = 10;
            this.memberRequestDateColumn.Name = "memberRequestDateColumn";
            this.memberRequestDateColumn.ReadOnly = true;
            // 
            // memberRequestStatusColumn
            // 
            this.memberRequestStatusColumn.HeaderText = "Status";
            this.memberRequestStatusColumn.MinimumWidth = 10;
            this.memberRequestStatusColumn.Name = "memberRequestStatusColumn";
            this.memberRequestStatusColumn.ReadOnly = true;
            // 
            // approveMemberButton
            // 
            this.approveMemberButton.Location = new System.Drawing.Point(20, 478);
            this.approveMemberButton.Name = "approveMemberButton";
            this.approveMemberButton.Size = new System.Drawing.Size(190, 42);
            this.approveMemberButton.TabIndex = 1;
            this.approveMemberButton.Text = "Review / approve request";
            this.approveMemberButton.UseVisualStyleBackColor = true;
            this.approveMemberButton.Click += new System.EventHandler(this.ReviewMemberRequestButton_Click);
            // 
            // declineMemberButton
            // 
            this.declineMemberButton.Location = new System.Drawing.Point(226, 478);
            this.declineMemberButton.Name = "declineMemberButton";
            this.declineMemberButton.Size = new System.Drawing.Size(190, 42);
            this.declineMemberButton.TabIndex = 2;
            this.declineMemberButton.Text = "Review / decline request";
            this.declineMemberButton.UseVisualStyleBackColor = true;
            this.declineMemberButton.Click += new System.EventHandler(this.ReviewMemberRequestButton_Click);
            // 
            // managedCommunitiesTabPage
            // 
            this.managedCommunitiesTabPage.Controls.Add(this.managedCommunitiesGrid);
            this.managedCommunitiesTabPage.Controls.Add(this.investInManagedCommunityButton);
            this.managedCommunitiesTabPage.Location = new System.Drawing.Point(8, 51);
            this.managedCommunitiesTabPage.Name = "managedCommunitiesTabPage";
            this.managedCommunitiesTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.managedCommunitiesTabPage.Size = new System.Drawing.Size(1171, 561);
            this.managedCommunitiesTabPage.TabIndex = 1;
            this.managedCommunitiesTabPage.Text = "Communities I manage";
            this.managedCommunitiesTabPage.UseVisualStyleBackColor = true;
            // 
            // managedCommunitiesGrid
            // 
            this.managedCommunitiesGrid.AllowUserToAddRows = false;
            this.managedCommunitiesGrid.AllowUserToDeleteRows = false;
            this.managedCommunitiesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.managedCommunitiesGrid.BackgroundColor = System.Drawing.Color.White;
            this.managedCommunitiesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.managedCommunitiesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.managedCommunityNameColumn,
            this.memberCountColumn,
            this.managedInvestmentColumn,
            this.managedProfitColumn});
            this.managedCommunitiesGrid.Location = new System.Drawing.Point(20, 20);
            this.managedCommunitiesGrid.MultiSelect = false;
            this.managedCommunitiesGrid.Name = "managedCommunitiesGrid";
            this.managedCommunitiesGrid.ReadOnly = true;
            this.managedCommunitiesGrid.RowHeadersVisible = false;
            this.managedCommunitiesGrid.RowHeadersWidth = 82;
            this.managedCommunitiesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.managedCommunitiesGrid.Size = new System.Drawing.Size(1135, 430);
            this.managedCommunitiesGrid.TabIndex = 0;
            // 
            // managedCommunityNameColumn
            // 
            this.managedCommunityNameColumn.HeaderText = "Community";
            this.managedCommunityNameColumn.MinimumWidth = 10;
            this.managedCommunityNameColumn.Name = "managedCommunityNameColumn";
            this.managedCommunityNameColumn.ReadOnly = true;
            // 
            // memberCountColumn
            // 
            this.memberCountColumn.HeaderText = "Members";
            this.memberCountColumn.MinimumWidth = 10;
            this.memberCountColumn.Name = "memberCountColumn";
            this.memberCountColumn.ReadOnly = true;
            // 
            // managedInvestmentColumn
            // 
            this.managedInvestmentColumn.HeaderText = "Total investment";
            this.managedInvestmentColumn.MinimumWidth = 10;
            this.managedInvestmentColumn.Name = "managedInvestmentColumn";
            this.managedInvestmentColumn.ReadOnly = true;
            // 
            // managedProfitColumn
            // 
            this.managedProfitColumn.HeaderText = "Profit";
            this.managedProfitColumn.MinimumWidth = 10;
            this.managedProfitColumn.Name = "managedProfitColumn";
            this.managedProfitColumn.ReadOnly = true;
            // 
            // investInManagedCommunityButton
            // 
            this.investInManagedCommunityButton.Location = new System.Drawing.Point(20, 478);
            this.investInManagedCommunityButton.Name = "investInManagedCommunityButton";
            this.investInManagedCommunityButton.Size = new System.Drawing.Size(220, 42);
            this.investInManagedCommunityButton.TabIndex = 1;
            this.investInManagedCommunityButton.Text = "Invest in selected community";
            this.investInManagedCommunityButton.UseVisualStyleBackColor = true;
            this.investInManagedCommunityButton.Click += new System.EventHandler(this.InvestInManagedCommunityButton_Click);
            // 
            // joinRequestsTabPage
            // 
            this.joinRequestsTabPage.Controls.Add(this.joinRequestsGrid);
            this.joinRequestsTabPage.Controls.Add(this.applyToJoinButton);
            this.joinRequestsTabPage.Location = new System.Drawing.Point(8, 51);
            this.joinRequestsTabPage.Name = "joinRequestsTabPage";
            this.joinRequestsTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.joinRequestsTabPage.Size = new System.Drawing.Size(1171, 561);
            this.joinRequestsTabPage.TabIndex = 2;
            this.joinRequestsTabPage.Text = "Apply to join";
            this.joinRequestsTabPage.UseVisualStyleBackColor = true;
            // 
            // joinRequestsGrid
            // 
            this.joinRequestsGrid.AllowUserToAddRows = false;
            this.joinRequestsGrid.AllowUserToDeleteRows = false;
            this.joinRequestsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.joinRequestsGrid.BackgroundColor = System.Drawing.Color.White;
            this.joinRequestsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.joinRequestsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.appliedCommunityColumn,
            this.communityManagerColumn,
            this.applicationDateColumn,
            this.applicationStatusColumn});
            this.joinRequestsGrid.Location = new System.Drawing.Point(20, 20);
            this.joinRequestsGrid.MultiSelect = false;
            this.joinRequestsGrid.Name = "joinRequestsGrid";
            this.joinRequestsGrid.ReadOnly = true;
            this.joinRequestsGrid.RowHeadersVisible = false;
            this.joinRequestsGrid.RowHeadersWidth = 82;
            this.joinRequestsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.joinRequestsGrid.Size = new System.Drawing.Size(1135, 430);
            this.joinRequestsGrid.TabIndex = 0;
            // 
            // appliedCommunityColumn
            // 
            this.appliedCommunityColumn.HeaderText = "Community";
            this.appliedCommunityColumn.MinimumWidth = 10;
            this.appliedCommunityColumn.Name = "appliedCommunityColumn";
            this.appliedCommunityColumn.ReadOnly = true;
            // 
            // communityManagerColumn
            // 
            this.communityManagerColumn.HeaderText = "Manager";
            this.communityManagerColumn.MinimumWidth = 10;
            this.communityManagerColumn.Name = "communityManagerColumn";
            this.communityManagerColumn.ReadOnly = true;
            // 
            // applicationDateColumn
            // 
            this.applicationDateColumn.HeaderText = "Application date";
            this.applicationDateColumn.MinimumWidth = 10;
            this.applicationDateColumn.Name = "applicationDateColumn";
            this.applicationDateColumn.ReadOnly = true;
            // 
            // applicationStatusColumn
            // 
            this.applicationStatusColumn.HeaderText = "Status";
            this.applicationStatusColumn.MinimumWidth = 10;
            this.applicationStatusColumn.Name = "applicationStatusColumn";
            this.applicationStatusColumn.ReadOnly = true;
            // 
            // applyToJoinButton
            // 
            this.applyToJoinButton.Location = new System.Drawing.Point(20, 478);
            this.applyToJoinButton.Name = "applyToJoinButton";
            this.applyToJoinButton.Size = new System.Drawing.Size(190, 42);
            this.applyToJoinButton.TabIndex = 1;
            this.applyToJoinButton.Text = "Apply to join selected";
            this.applyToJoinButton.UseVisualStyleBackColor = true;
            this.applyToJoinButton.Click += new System.EventHandler(this.ApplyToJoinButton_Click);
            // 
            // myMembershipsTabPage
            // 
            this.myMembershipsTabPage.Controls.Add(this.myMembershipsGrid);
            this.myMembershipsTabPage.Location = new System.Drawing.Point(8, 51);
            this.myMembershipsTabPage.Name = "myMembershipsTabPage";
            this.myMembershipsTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.myMembershipsTabPage.Size = new System.Drawing.Size(1171, 561);
            this.myMembershipsTabPage.TabIndex = 3;
            this.myMembershipsTabPage.Text = "Communities I joined";
            this.myMembershipsTabPage.UseVisualStyleBackColor = true;
            // 
            // myMembershipsGrid
            // 
            this.myMembershipsGrid.AllowUserToAddRows = false;
            this.myMembershipsGrid.AllowUserToDeleteRows = false;
            this.myMembershipsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.myMembershipsGrid.BackgroundColor = System.Drawing.Color.White;
            this.myMembershipsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.myMembershipsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.memberCommunityColumn,
            this.myRoleColumn,
            this.joinedDateColumn,
            this.membershipStatusColumn});
            this.myMembershipsGrid.Location = new System.Drawing.Point(20, 20);
            this.myMembershipsGrid.MultiSelect = false;
            this.myMembershipsGrid.Name = "myMembershipsGrid";
            this.myMembershipsGrid.ReadOnly = true;
            this.myMembershipsGrid.RowHeadersVisible = false;
            this.myMembershipsGrid.RowHeadersWidth = 82;
            this.myMembershipsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.myMembershipsGrid.Size = new System.Drawing.Size(1135, 500);
            this.myMembershipsGrid.TabIndex = 0;
            // 
            // memberCommunityColumn
            // 
            this.memberCommunityColumn.HeaderText = "Community";
            this.memberCommunityColumn.MinimumWidth = 10;
            this.memberCommunityColumn.Name = "memberCommunityColumn";
            this.memberCommunityColumn.ReadOnly = true;
            // 
            // myRoleColumn
            // 
            this.myRoleColumn.HeaderText = "My role";
            this.myRoleColumn.MinimumWidth = 10;
            this.myRoleColumn.Name = "myRoleColumn";
            this.myRoleColumn.ReadOnly = true;
            // 
            // joinedDateColumn
            // 
            this.joinedDateColumn.HeaderText = "Joined date";
            this.joinedDateColumn.MinimumWidth = 10;
            this.joinedDateColumn.Name = "joinedDateColumn";
            this.joinedDateColumn.ReadOnly = true;
            // 
            // membershipStatusColumn
            // 
            this.membershipStatusColumn.HeaderText = "Status";
            this.membershipStatusColumn.MinimumWidth = 10;
            this.membershipStatusColumn.Name = "membershipStatusColumn";
            this.membershipStatusColumn.ReadOnly = true;
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(237)))), ((int)(((byte)(145)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.logOutButton);
            this.Controls.Add(this.membershipsButton);
            this.Controls.Add(this.applyCommunityButton);
            this.Controls.Add(this.investButton);
            this.Controls.Add(this.managedCommunitiesButton);
            this.Controls.Add(this.reviewRequestsButton);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form7";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manager dashboard";
            this.managerTabControl.ResumeLayout(false);
            this.memberRequestsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memberRequestsGrid)).EndInit();
            this.managedCommunitiesTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.managedCommunitiesGrid)).EndInit();
            this.joinRequestsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.joinRequestsGrid)).EndInit();
            this.myMembershipsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.myMembershipsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button logOutButton;
        private System.Windows.Forms.Button reviewRequestsButton;
        private System.Windows.Forms.Button managedCommunitiesButton;
        private System.Windows.Forms.Button investButton;
        private System.Windows.Forms.Button applyCommunityButton;
        private System.Windows.Forms.Button membershipsButton;
        private System.Windows.Forms.TabControl managerTabControl;
        private System.Windows.Forms.TabPage memberRequestsTabPage;
        private System.Windows.Forms.DataGridView memberRequestsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn requestCommunityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberRequestDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberRequestStatusColumn;
        private System.Windows.Forms.Button approveMemberButton;
        private System.Windows.Forms.Button declineMemberButton;
        private System.Windows.Forms.TabPage managedCommunitiesTabPage;
        private System.Windows.Forms.DataGridView managedCommunitiesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn managedCommunityNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberCountColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn managedInvestmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn managedProfitColumn;
        private System.Windows.Forms.Button investInManagedCommunityButton;
        private System.Windows.Forms.TabPage joinRequestsTabPage;
        private System.Windows.Forms.DataGridView joinRequestsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn appliedCommunityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityManagerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationStatusColumn;
        private System.Windows.Forms.Button applyToJoinButton;
        private System.Windows.Forms.TabPage myMembershipsTabPage;
        private System.Windows.Forms.DataGridView myMembershipsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberCommunityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn myRoleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn joinedDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn membershipStatusColumn;
    }
}
