namespace Growmity
{
    partial class Form5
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.titleLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.backButton = new System.Windows.Forms.Button();
            this.communitiesDataGridView = new System.Windows.Forms.DataGridView();
            this.communityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previousInvestmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currentInvestmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.profitColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.membershipColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.joinCommunityButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.communitiesDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.titleLabel.Location = new System.Drawing.Point(27, 38);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(575, 86);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Join a community";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.descriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.descriptionLabel.Location = new System.Drawing.Point(35, 131);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(822, 37);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Available communities and their investment details will appear here.";
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.Location = new System.Drawing.Point(1100, 38);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(115, 43);
            this.backButton.TabIndex = 4;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // communitiesDataGridView
            // 
            this.communitiesDataGridView.AllowUserToAddRows = false;
            this.communitiesDataGridView.AllowUserToDeleteRows = false;
            this.communitiesDataGridView.AllowUserToResizeRows = false;
            this.communitiesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.communitiesDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.communitiesDataGridView.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.communitiesDataGridView.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.communitiesDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.communitiesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.communitiesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.communityColumn,
            this.previousInvestmentColumn,
            this.currentInvestmentColumn,
            this.profitColumn,
            this.membershipColumn});
            this.communitiesDataGridView.EnableHeadersVisualStyles = false;
            this.communitiesDataGridView.Location = new System.Drawing.Point(42, 186);
            this.communitiesDataGridView.MultiSelect = false;
            this.communitiesDataGridView.Name = "communitiesDataGridView";
            this.communitiesDataGridView.ReadOnly = true;
            this.communitiesDataGridView.RowHeadersVisible = false;
            this.communitiesDataGridView.RowHeadersWidth = 51;
            this.communitiesDataGridView.RowTemplate.Height = 36;
            this.communitiesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.communitiesDataGridView.Size = new System.Drawing.Size(1174, 500);
            this.communitiesDataGridView.TabIndex = 2;
            // 
            // communityColumn
            // 
            this.communityColumn.HeaderText = "Community";
            this.communityColumn.MinimumWidth = 8;
            this.communityColumn.Name = "communityColumn";
            this.communityColumn.ReadOnly = true;
            // 
            // previousInvestmentColumn
            // 
            this.previousInvestmentColumn.HeaderText = "Previous investment";
            this.previousInvestmentColumn.MinimumWidth = 8;
            this.previousInvestmentColumn.Name = "previousInvestmentColumn";
            this.previousInvestmentColumn.ReadOnly = true;
            // 
            // currentInvestmentColumn
            // 
            this.currentInvestmentColumn.HeaderText = "Current investment";
            this.currentInvestmentColumn.MinimumWidth = 8;
            this.currentInvestmentColumn.Name = "currentInvestmentColumn";
            this.currentInvestmentColumn.ReadOnly = true;
            // 
            // profitColumn
            // 
            this.profitColumn.HeaderText = "Profit";
            this.profitColumn.MinimumWidth = 8;
            this.profitColumn.Name = "profitColumn";
            this.profitColumn.ReadOnly = true;
            // 
            // membershipColumn
            // 
            this.membershipColumn.HeaderText = "Membership";
            this.membershipColumn.MinimumWidth = 8;
            this.membershipColumn.Name = "membershipColumn";
            this.membershipColumn.ReadOnly = true;
            // 
            // joinCommunityButton
            // 
            this.joinCommunityButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(78)))));
            this.joinCommunityButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.joinCommunityButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.joinCommunityButton.ForeColor = System.Drawing.Color.White;
            this.joinCommunityButton.Location = new System.Drawing.Point(42, 703);
            this.joinCommunityButton.Name = "joinCommunityButton";
            this.joinCommunityButton.Size = new System.Drawing.Size(230, 44);
            this.joinCommunityButton.TabIndex = 3;
            this.joinCommunityButton.Text = "Join Selected Community";
            this.joinCommunityButton.UseVisualStyleBackColor = false;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(237)))), ((int)(((byte)(145)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.joinCommunityButton);
            this.Controls.Add(this.communitiesDataGridView);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Name = "Form5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Join a community";
            ((System.ComponentModel.ISupportInitialize)(this.communitiesDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.DataGridView communitiesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn previousInvestmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn currentInvestmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn profitColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn membershipColumn;
        private System.Windows.Forms.Button joinCommunityButton;
    }
}
