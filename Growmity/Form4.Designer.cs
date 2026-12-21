namespace Growmity
{
    partial class Form4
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
            this.backButton = new System.Windows.Forms.Button();
            this.addInvestmentButton = new System.Windows.Forms.Button();
            this.communitiesDataGridView = new System.Windows.Forms.DataGridView();
            this.communityIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.communityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.investmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.profitColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.communitiesDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(43)))), ((int)(((byte)(62)))));
            this.titleLabel.Location = new System.Drawing.Point(48, 34);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(343, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "My Communities";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.descriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.descriptionLabel.Location = new System.Drawing.Point(56, 120);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(414, 25);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "View your communities, investments, and profit.";
            // 
            // backButton
            // 
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.Location = new System.Drawing.Point(1100, 38);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(115, 38);
            this.backButton.TabIndex = 3;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // addInvestmentButton
            // 
            this.addInvestmentButton.BackColor = System.Drawing.Color.FromArgb(65, 105, 78);
            this.addInvestmentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addInvestmentButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.addInvestmentButton.ForeColor = System.Drawing.Color.White;
            this.addInvestmentButton.Location = new System.Drawing.Point(900, 118);
            this.addInvestmentButton.Name = "addInvestmentButton";
            this.addInvestmentButton.Size = new System.Drawing.Size(275, 42);
            this.addInvestmentButton.TabIndex = 4;
            this.addInvestmentButton.Text = "Add / remove investment";
            this.addInvestmentButton.UseVisualStyleBackColor = false;
            this.addInvestmentButton.Click += new System.EventHandler(this.AddInvestmentButton_Click);
            // 
            // communitiesDataGridView
            // 
            this.communitiesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.communitiesDataGridView.BackgroundColor = System.Drawing.SystemColors.MenuBar;
            this.communitiesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.communitiesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.communityIdColumn,
            this.communityColumn,
            this.investmentColumn,
            this.profitColumn});
            this.communitiesDataGridView.Location = new System.Drawing.Point(41, 184);
            this.communitiesDataGridView.Name = "communitiesDataGridView";
            this.communitiesDataGridView.RowHeadersWidth = 51;
            this.communitiesDataGridView.RowTemplate.Height = 29;
            this.communitiesDataGridView.Size = new System.Drawing.Size(1174, 540);
            this.communitiesDataGridView.TabIndex = 2;
            // 
            // communityIdColumn
            // 
            this.communityIdColumn.HeaderText = "CommunityId";
            this.communityIdColumn.Name = "communityIdColumn";
            this.communityIdColumn.Visible = false;
            // 
            // communityColumn
            // 
            this.communityColumn.HeaderText = "Community";
            this.communityColumn.MinimumWidth = 8;
            this.communityColumn.Name = "communityColumn";
            // 
            // investmentColumn
            // 
            this.investmentColumn.HeaderText = "Investment";
            this.investmentColumn.MinimumWidth = 8;
            this.investmentColumn.Name = "investmentColumn";
            // 
            // profitColumn
            // 
            this.profitColumn.HeaderText = "Profit";
            this.profitColumn.MinimumWidth = 8;
            this.profitColumn.Name = "profitColumn";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(237)))), ((int)(((byte)(145)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.addInvestmentButton);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.communitiesDataGridView);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My communities";
            ((System.ComponentModel.ISupportInitialize)(this.communitiesDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button addInvestmentButton;
        private System.Windows.Forms.DataGridView communitiesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn investmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn profitColumn;
    }
}
