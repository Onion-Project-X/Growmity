namespace Growmity
{
    partial class Form14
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

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.communitiesGrid = new System.Windows.Forms.DataGridView();
            this.communityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.membersColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.investmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.profitColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.backButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.communitiesGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(80, 35);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(459, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Communities I manage";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(88, 121);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(353, 23);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Managed community details. Data is UI-only.";
            // 
            // communitiesGrid
            // 
            this.communitiesGrid.AllowUserToAddRows = false;
            this.communitiesGrid.AllowUserToDeleteRows = false;
            this.communitiesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.communitiesGrid.BackgroundColor = System.Drawing.SystemColors.MenuBar;
            this.communitiesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.communitiesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.communityColumn,
            this.membersColumn,
            this.investmentColumn,
            this.profitColumn});
            this.communitiesGrid.Location = new System.Drawing.Point(86, 194);
            this.communitiesGrid.MultiSelect = false;
            this.communitiesGrid.Name = "communitiesGrid";
            this.communitiesGrid.ReadOnly = true;
            this.communitiesGrid.RowHeadersVisible = false;
            this.communitiesGrid.RowHeadersWidth = 82;
            this.communitiesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.communitiesGrid.Size = new System.Drawing.Size(1108, 470);
            this.communitiesGrid.TabIndex = 2;
            // 
            // communityColumn
            // 
            this.communityColumn.HeaderText = "Community";
            this.communityColumn.MinimumWidth = 10;
            this.communityColumn.Name = "communityColumn";
            this.communityColumn.ReadOnly = true;
            // 
            // membersColumn
            // 
            this.membersColumn.HeaderText = "Members";
            this.membersColumn.MinimumWidth = 10;
            this.membersColumn.Name = "membersColumn";
            this.membersColumn.ReadOnly = true;
            // 
            // investmentColumn
            // 
            this.investmentColumn.HeaderText = "Total investment";
            this.investmentColumn.MinimumWidth = 10;
            this.investmentColumn.Name = "investmentColumn";
            this.investmentColumn.ReadOnly = true;
            // 
            // profitColumn
            // 
            this.profitColumn.HeaderText = "Profit";
            this.profitColumn.MinimumWidth = 10;
            this.profitColumn.Name = "profitColumn";
            this.profitColumn.ReadOnly = true;
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.SystemColors.MenuBar;
            this.backButton.Location = new System.Drawing.Point(1074, 38);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 44);
            this.backButton.TabIndex = 3;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // Form14
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(190)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.communitiesGrid);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form14";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Communities I manage";
            ((System.ComponentModel.ISupportInitialize)(this.communitiesGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.DataGridView communitiesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn membersColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn investmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn profitColumn;
        private System.Windows.Forms.Button backButton;
    }
}
