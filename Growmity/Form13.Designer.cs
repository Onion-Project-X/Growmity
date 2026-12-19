namespace Growmity
{
    partial class Form13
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
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.backButton = new System.Windows.Forms.Button();
            this.logOutButton = new System.Windows.Forms.Button();
            this.adminTabs = new System.Windows.Forms.TabControl();
            this.communitiesTab = new System.Windows.Forms.TabPage();
            this.communitiesGrid = new System.Windows.Forms.DataGridView();
            this.communityNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.managerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categoryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.communityMembersColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.communityStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.editCommunityButton = new System.Windows.Forms.Button();
            this.deleteCommunityButton = new System.Windows.Forms.Button();
            this.applicationsTab = new System.Windows.Forms.TabPage();
            this.applicationsGrid = new System.Windows.Forms.DataGridView();
            this.applicationCommunityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicantColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationCategoryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reviewApplicationButton = new System.Windows.Forms.Button();
            this.approveApplicationButton = new System.Windows.Forms.Button();
            this.rejectApplicationButton = new System.Windows.Forms.Button();
            this.membersTab = new System.Windows.Forms.TabPage();
            this.membersGrid = new System.Windows.Forms.DataGridView();
            this.memberNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memberEmailColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memberRoleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memberStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.manageMemberButton = new System.Windows.Forms.Button();
            this.investmentsTab = new System.Windows.Forms.TabPage();
            this.investmentsGrid = new System.Windows.Forms.DataGridView();
            this.investmentCommunityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.investmentManagerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalInvestmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalProfitColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.investmentStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reviewInvestmentButton = new System.Windows.Forms.Button();
            this.adminTabs.SuspendLayout();
            this.communitiesTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.communitiesGrid)).BeginInit();
            this.applicationsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.applicationsGrid)).BeginInit();
            this.membersTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.membersGrid)).BeginInit();
            this.investmentsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.investmentsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.titleLabel.Location = new System.Drawing.Point(36, -1);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(360, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Admin dashboard";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.subtitleLabel.Location = new System.Drawing.Point(44, 72);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(483, 23);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Review communities, applications, members, and investments.";
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.backButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.backButton.Location = new System.Drawing.Point(970, 27);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 49);
            this.backButton.TabIndex = 2;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // logOutButton
            // 
            this.logOutButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.logOutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logOutButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.logOutButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.logOutButton.Location = new System.Drawing.Point(1110, 27);
            this.logOutButton.Name = "logOutButton";
            this.logOutButton.Size = new System.Drawing.Size(120, 49);
            this.logOutButton.TabIndex = 4;
            this.logOutButton.Text = "Log out";
            this.logOutButton.UseVisualStyleBackColor = false;
            this.logOutButton.Click += new System.EventHandler(this.LogOutButton_Click);
            // 
            // adminTabs
            // 
            this.adminTabs.Controls.Add(this.communitiesTab);
            this.adminTabs.Controls.Add(this.applicationsTab);
            this.adminTabs.Controls.Add(this.membersTab);
            this.adminTabs.Controls.Add(this.investmentsTab);
            this.adminTabs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.adminTabs.Location = new System.Drawing.Point(43, 112);
            this.adminTabs.Name = "adminTabs";
            this.adminTabs.SelectedIndex = 0;
            this.adminTabs.Size = new System.Drawing.Size(1187, 620);
            this.adminTabs.TabIndex = 3;
            // 
            // communitiesTab
            // 
            this.communitiesTab.Controls.Add(this.communitiesGrid);
            this.communitiesTab.Controls.Add(this.editCommunityButton);
            this.communitiesTab.Controls.Add(this.deleteCommunityButton);
            this.communitiesTab.Location = new System.Drawing.Point(4, 32);
            this.communitiesTab.Name = "communitiesTab";
            this.communitiesTab.Padding = new System.Windows.Forms.Padding(12);
            this.communitiesTab.Size = new System.Drawing.Size(1179, 584);
            this.communitiesTab.TabIndex = 0;
            this.communitiesTab.Text = "All communities";
            this.communitiesTab.UseVisualStyleBackColor = true;
            // 
            // communitiesGrid
            // 
            this.communitiesGrid.AllowUserToAddRows = false;
            this.communitiesGrid.AllowUserToDeleteRows = false;
            this.communitiesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.communitiesGrid.BackgroundColor = System.Drawing.SystemColors.MenuBar;
            this.communitiesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.communitiesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.communityNameColumn,
            this.managerColumn,
            this.categoryColumn,
            this.communityMembersColumn,
            this.communityStatusColumn});
            this.communitiesGrid.Location = new System.Drawing.Point(0, 56);
            this.communitiesGrid.MultiSelect = false;
            this.communitiesGrid.Name = "communitiesGrid";
            this.communitiesGrid.ReadOnly = true;
            this.communitiesGrid.RowHeadersVisible = false;
            this.communitiesGrid.RowHeadersWidth = 82;
            this.communitiesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.communitiesGrid.Size = new System.Drawing.Size(1135, 430);
            this.communitiesGrid.TabIndex = 0;
            // 
            // communityNameColumn
            // 
            this.communityNameColumn.HeaderText = "Community";
            this.communityNameColumn.MinimumWidth = 10;
            this.communityNameColumn.Name = "communityNameColumn";
            this.communityNameColumn.ReadOnly = true;
            // 
            // managerColumn
            // 
            this.managerColumn.HeaderText = "Manager";
            this.managerColumn.MinimumWidth = 10;
            this.managerColumn.Name = "managerColumn";
            this.managerColumn.ReadOnly = true;
            // 
            // categoryColumn
            // 
            this.categoryColumn.HeaderText = "Category";
            this.categoryColumn.MinimumWidth = 10;
            this.categoryColumn.Name = "categoryColumn";
            this.categoryColumn.ReadOnly = true;
            // 
            // communityMembersColumn
            // 
            this.communityMembersColumn.HeaderText = "Members";
            this.communityMembersColumn.MinimumWidth = 10;
            this.communityMembersColumn.Name = "communityMembersColumn";
            this.communityMembersColumn.ReadOnly = true;
            // 
            // communityStatusColumn
            // 
            this.communityStatusColumn.HeaderText = "Status";
            this.communityStatusColumn.MinimumWidth = 10;
            this.communityStatusColumn.Name = "communityStatusColumn";
            this.communityStatusColumn.ReadOnly = true;
            // 
            // editCommunityButton
            // 
            this.editCommunityButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.editCommunityButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editCommunityButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.editCommunityButton.ForeColor = System.Drawing.Color.White;
            this.editCommunityButton.Location = new System.Drawing.Point(15, 492);
            this.editCommunityButton.Name = "editCommunityButton";
            this.editCommunityButton.Size = new System.Drawing.Size(190, 42);
            this.editCommunityButton.TabIndex = 1;
            this.editCommunityButton.Text = "Manage selected community";
            this.editCommunityButton.UseVisualStyleBackColor = false;
            this.editCommunityButton.Click += new System.EventHandler(this.editCommunityButton_Click);
            // 
            // deleteCommunityButton
            // 
            this.deleteCommunityButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.deleteCommunityButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteCommunityButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.deleteCommunityButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.deleteCommunityButton.Location = new System.Drawing.Point(227, 492);
            this.deleteCommunityButton.Name = "deleteCommunityButton";
            this.deleteCommunityButton.Size = new System.Drawing.Size(190, 42);
            this.deleteCommunityButton.TabIndex = 2;
            this.deleteCommunityButton.Text = "Delete selected community";
            this.deleteCommunityButton.UseVisualStyleBackColor = false;
            // 
            // applicationsTab
            // 
            this.applicationsTab.Controls.Add(this.applicationsGrid);
            this.applicationsTab.Controls.Add(this.reviewApplicationButton);
            this.applicationsTab.Controls.Add(this.approveApplicationButton);
            this.applicationsTab.Controls.Add(this.rejectApplicationButton);
            this.applicationsTab.Location = new System.Drawing.Point(4, 32);
            this.applicationsTab.Name = "applicationsTab";
            this.applicationsTab.Padding = new System.Windows.Forms.Padding(12);
            this.applicationsTab.Size = new System.Drawing.Size(1179, 584);
            this.applicationsTab.TabIndex = 1;
            this.applicationsTab.Text = "Community applications";
            this.applicationsTab.UseVisualStyleBackColor = true;
            // 
            // applicationsGrid
            // 
            this.applicationsGrid.AllowUserToAddRows = false;
            this.applicationsGrid.AllowUserToDeleteRows = false;
            this.applicationsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.applicationsGrid.BackgroundColor = System.Drawing.Color.White;
            this.applicationsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.applicationsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.applicationCommunityColumn,
            this.applicantColumn,
            this.applicationCategoryColumn,
            this.applicationDateColumn,
            this.applicationStatusColumn});
            this.applicationsGrid.Location = new System.Drawing.Point(20, 20);
            this.applicationsGrid.MultiSelect = false;
            this.applicationsGrid.Name = "applicationsGrid";
            this.applicationsGrid.ReadOnly = true;
            this.applicationsGrid.RowHeadersVisible = false;
            this.applicationsGrid.RowHeadersWidth = 82;
            this.applicationsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.applicationsGrid.Size = new System.Drawing.Size(1135, 430);
            this.applicationsGrid.TabIndex = 0;
            // 
            // applicationCommunityColumn
            // 
            this.applicationCommunityColumn.HeaderText = "Proposed community";
            this.applicationCommunityColumn.MinimumWidth = 10;
            this.applicationCommunityColumn.Name = "applicationCommunityColumn";
            this.applicationCommunityColumn.ReadOnly = true;
            // 
            // applicantColumn
            // 
            this.applicantColumn.HeaderText = "Applicant";
            this.applicantColumn.MinimumWidth = 10;
            this.applicantColumn.Name = "applicantColumn";
            this.applicantColumn.ReadOnly = true;
            // 
            // applicationCategoryColumn
            // 
            this.applicationCategoryColumn.HeaderText = "Category";
            this.applicationCategoryColumn.MinimumWidth = 10;
            this.applicationCategoryColumn.Name = "applicationCategoryColumn";
            this.applicationCategoryColumn.ReadOnly = true;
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
            // reviewApplicationButton
            // 
            this.reviewApplicationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(158)))), ((int)(((byte)(181)))));
            this.reviewApplicationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reviewApplicationButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.reviewApplicationButton.Location = new System.Drawing.Point(20, 478);
            this.reviewApplicationButton.Name = "reviewApplicationButton";
            this.reviewApplicationButton.Size = new System.Drawing.Size(190, 42);
            this.reviewApplicationButton.TabIndex = 1;
            this.reviewApplicationButton.Text = "Review application";
            this.reviewApplicationButton.UseVisualStyleBackColor = true;
            // 
            // approveApplicationButton
            // 
            this.approveApplicationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(158)))), ((int)(((byte)(181)))));
            this.approveApplicationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.approveApplicationButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.approveApplicationButton.Location = new System.Drawing.Point(226, 478);
            this.approveApplicationButton.Name = "approveApplicationButton";
            this.approveApplicationButton.Size = new System.Drawing.Size(190, 42);
            this.approveApplicationButton.TabIndex = 2;
            this.approveApplicationButton.Text = "Approve community";
            this.approveApplicationButton.UseVisualStyleBackColor = true;
            // 
            // rejectApplicationButton
            // 
            this.rejectApplicationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(158)))), ((int)(((byte)(181)))));
            this.rejectApplicationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rejectApplicationButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.rejectApplicationButton.Location = new System.Drawing.Point(432, 478);
            this.rejectApplicationButton.Name = "rejectApplicationButton";
            this.rejectApplicationButton.Size = new System.Drawing.Size(190, 42);
            this.rejectApplicationButton.TabIndex = 3;
            this.rejectApplicationButton.Text = "Reject application";
            this.rejectApplicationButton.UseVisualStyleBackColor = true;
            // 
            // membersTab
            // 
            this.membersTab.Controls.Add(this.membersGrid);
            this.membersTab.Controls.Add(this.manageMemberButton);
            this.membersTab.Location = new System.Drawing.Point(4, 32);
            this.membersTab.Name = "membersTab";
            this.membersTab.Padding = new System.Windows.Forms.Padding(12);
            this.membersTab.Size = new System.Drawing.Size(1179, 584);
            this.membersTab.TabIndex = 2;
            this.membersTab.Text = "Members and managers";
            this.membersTab.UseVisualStyleBackColor = true;
            // 
            // membersGrid
            // 
            this.membersGrid.AllowUserToAddRows = false;
            this.membersGrid.AllowUserToDeleteRows = false;
            this.membersGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.membersGrid.BackgroundColor = System.Drawing.Color.White;
            this.membersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.membersGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.memberNameColumn,
            this.memberEmailColumn,
            this.memberRoleColumn,
            this.memberStatusColumn});
            this.membersGrid.Location = new System.Drawing.Point(20, 20);
            this.membersGrid.MultiSelect = false;
            this.membersGrid.Name = "membersGrid";
            this.membersGrid.ReadOnly = true;
            this.membersGrid.RowHeadersVisible = false;
            this.membersGrid.RowHeadersWidth = 82;
            this.membersGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.membersGrid.Size = new System.Drawing.Size(1135, 430);
            this.membersGrid.TabIndex = 0;
            // 
            // memberNameColumn
            // 
            this.memberNameColumn.HeaderText = "Name";
            this.memberNameColumn.MinimumWidth = 10;
            this.memberNameColumn.Name = "memberNameColumn";
            this.memberNameColumn.ReadOnly = true;
            // 
            // memberEmailColumn
            // 
            this.memberEmailColumn.HeaderText = "Email";
            this.memberEmailColumn.MinimumWidth = 10;
            this.memberEmailColumn.Name = "memberEmailColumn";
            this.memberEmailColumn.ReadOnly = true;
            // 
            // memberRoleColumn
            // 
            this.memberRoleColumn.HeaderText = "Role";
            this.memberRoleColumn.MinimumWidth = 10;
            this.memberRoleColumn.Name = "memberRoleColumn";
            this.memberRoleColumn.ReadOnly = true;
            // 
            // memberStatusColumn
            // 
            this.memberStatusColumn.HeaderText = "Status";
            this.memberStatusColumn.MinimumWidth = 10;
            this.memberStatusColumn.Name = "memberStatusColumn";
            this.memberStatusColumn.ReadOnly = true;
            // 
            // manageMemberButton
            // 
            this.manageMemberButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(158)))), ((int)(((byte)(181)))));
            this.manageMemberButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageMemberButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.manageMemberButton.Location = new System.Drawing.Point(20, 478);
            this.manageMemberButton.Name = "manageMemberButton";
            this.manageMemberButton.Size = new System.Drawing.Size(190, 42);
            this.manageMemberButton.TabIndex = 1;
            this.manageMemberButton.Text = "Manage selected account";
            this.manageMemberButton.UseVisualStyleBackColor = true;
            // 
            // investmentsTab
            // 
            this.investmentsTab.Controls.Add(this.investmentsGrid);
            this.investmentsTab.Controls.Add(this.reviewInvestmentButton);
            this.investmentsTab.Location = new System.Drawing.Point(4, 32);
            this.investmentsTab.Name = "investmentsTab";
            this.investmentsTab.Padding = new System.Windows.Forms.Padding(12);
            this.investmentsTab.Size = new System.Drawing.Size(1179, 584);
            this.investmentsTab.TabIndex = 3;
            this.investmentsTab.Text = "Investments";
            this.investmentsTab.UseVisualStyleBackColor = true;
            // 
            // investmentsGrid
            // 
            this.investmentsGrid.AllowUserToAddRows = false;
            this.investmentsGrid.AllowUserToDeleteRows = false;
            this.investmentsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.investmentsGrid.BackgroundColor = System.Drawing.Color.White;
            this.investmentsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.investmentsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.investmentCommunityColumn,
            this.investmentManagerColumn,
            this.totalInvestmentColumn,
            this.totalProfitColumn,
            this.investmentStatusColumn});
            this.investmentsGrid.Location = new System.Drawing.Point(20, 20);
            this.investmentsGrid.MultiSelect = false;
            this.investmentsGrid.Name = "investmentsGrid";
            this.investmentsGrid.ReadOnly = true;
            this.investmentsGrid.RowHeadersVisible = false;
            this.investmentsGrid.RowHeadersWidth = 82;
            this.investmentsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.investmentsGrid.Size = new System.Drawing.Size(1135, 430);
            this.investmentsGrid.TabIndex = 0;
            this.investmentsGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.investmentsGrid_CellContentClick);
            // 
            // investmentCommunityColumn
            // 
            this.investmentCommunityColumn.HeaderText = "Community";
            this.investmentCommunityColumn.MinimumWidth = 10;
            this.investmentCommunityColumn.Name = "investmentCommunityColumn";
            this.investmentCommunityColumn.ReadOnly = true;
            // 
            // investmentManagerColumn
            // 
            this.investmentManagerColumn.HeaderText = "Manager";
            this.investmentManagerColumn.MinimumWidth = 10;
            this.investmentManagerColumn.Name = "investmentManagerColumn";
            this.investmentManagerColumn.ReadOnly = true;
            // 
            // totalInvestmentColumn
            // 
            this.totalInvestmentColumn.HeaderText = "Investment";
            this.totalInvestmentColumn.MinimumWidth = 10;
            this.totalInvestmentColumn.Name = "totalInvestmentColumn";
            this.totalInvestmentColumn.ReadOnly = true;
            // 
            // totalProfitColumn
            // 
            this.totalProfitColumn.HeaderText = "Profit";
            this.totalProfitColumn.MinimumWidth = 10;
            this.totalProfitColumn.Name = "totalProfitColumn";
            this.totalProfitColumn.ReadOnly = true;
            // 
            // investmentStatusColumn
            // 
            this.investmentStatusColumn.HeaderText = "Status";
            this.investmentStatusColumn.MinimumWidth = 10;
            this.investmentStatusColumn.Name = "investmentStatusColumn";
            this.investmentStatusColumn.ReadOnly = true;
            // 
            // reviewInvestmentButton
            // 
            this.reviewInvestmentButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.reviewInvestmentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reviewInvestmentButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.reviewInvestmentButton.Location = new System.Drawing.Point(20, 478);
            this.reviewInvestmentButton.Name = "reviewInvestmentButton";
            this.reviewInvestmentButton.Size = new System.Drawing.Size(190, 42);
            this.reviewInvestmentButton.TabIndex = 1;
            this.reviewInvestmentButton.Text = "Review selected investment";
            this.reviewInvestmentButton.UseVisualStyleBackColor = false;
            // 
            // Form13
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(190)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.adminTabs);
            this.Controls.Add(this.logOutButton);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form13";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin dashboard";
            this.adminTabs.ResumeLayout(false);
            this.communitiesTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.communitiesGrid)).EndInit();
            this.applicationsTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.applicationsGrid)).EndInit();
            this.membersTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.membersGrid)).EndInit();
            this.investmentsTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.investmentsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button logOutButton;
        private System.Windows.Forms.TabControl adminTabs;
        private System.Windows.Forms.TabPage communitiesTab;
        private System.Windows.Forms.DataGridView communitiesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn managerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoryColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityMembersColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityStatusColumn;
        private System.Windows.Forms.Button editCommunityButton;
        private System.Windows.Forms.Button deleteCommunityButton;
        private System.Windows.Forms.TabPage applicationsTab;
        private System.Windows.Forms.DataGridView applicationsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationCommunityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicantColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationCategoryColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationStatusColumn;
        private System.Windows.Forms.Button reviewApplicationButton;
        private System.Windows.Forms.Button approveApplicationButton;
        private System.Windows.Forms.Button rejectApplicationButton;
        private System.Windows.Forms.TabPage membersTab;
        private System.Windows.Forms.DataGridView membersGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberEmailColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberRoleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberStatusColumn;
        private System.Windows.Forms.Button manageMemberButton;
        private System.Windows.Forms.TabPage investmentsTab;
        private System.Windows.Forms.DataGridView investmentsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn investmentCommunityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn investmentManagerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalInvestmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalProfitColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn investmentStatusColumn;
        private System.Windows.Forms.Button reviewInvestmentButton;
    }
}
