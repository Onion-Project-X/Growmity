namespace Growmity
{
    partial class Form15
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
            this.membershipsGrid = new System.Windows.Forms.DataGridView();
            this.communityIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.communityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.joinedDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.backButton = new System.Windows.Forms.Button();
            this.addInvestmentButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.membershipsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(80, 35);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(424, 54);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Communities I joined";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(88, 121);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(202, 23);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Your membership details.";
            // 
            // membershipsGrid
            // 
            this.membershipsGrid.AllowUserToAddRows = false;
            this.membershipsGrid.AllowUserToDeleteRows = false;
            this.membershipsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.membershipsGrid.BackgroundColor = System.Drawing.SystemColors.MenuBar;
            this.membershipsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.membershipsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.communityIdColumn,
            this.communityColumn,
            this.roleColumn,
            this.joinedDateColumn,
            this.statusColumn});
            this.membershipsGrid.Location = new System.Drawing.Point(86, 182);
            this.membershipsGrid.MultiSelect = false;
            this.membershipsGrid.Name = "membershipsGrid";
            this.membershipsGrid.ReadOnly = true;
            this.membershipsGrid.RowHeadersVisible = false;
            this.membershipsGrid.RowHeadersWidth = 82;
            this.membershipsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.membershipsGrid.Size = new System.Drawing.Size(1108, 470);
            this.membershipsGrid.TabIndex = 2;
            // 
            // communityIdColumn
            // 
            this.communityIdColumn.HeaderText = "CommunityId";
            this.communityIdColumn.MinimumWidth = 6;
            this.communityIdColumn.Name = "communityIdColumn";
            this.communityIdColumn.ReadOnly = true;
            this.communityIdColumn.Visible = false;
            // 
            // communityColumn
            // 
            this.communityColumn.HeaderText = "Community";
            this.communityColumn.MinimumWidth = 10;
            this.communityColumn.Name = "communityColumn";
            this.communityColumn.ReadOnly = true;
            // 
            // roleColumn
            // 
            this.roleColumn.HeaderText = "My role";
            this.roleColumn.MinimumWidth = 10;
            this.roleColumn.Name = "roleColumn";
            this.roleColumn.ReadOnly = true;
            // 
            // joinedDateColumn
            // 
            this.joinedDateColumn.HeaderText = "Joined date";
            this.joinedDateColumn.MinimumWidth = 10;
            this.joinedDateColumn.Name = "joinedDateColumn";
            this.joinedDateColumn.ReadOnly = true;
            // 
            // statusColumn
            // 
            this.statusColumn.HeaderText = "Status";
            this.statusColumn.MinimumWidth = 10;
            this.statusColumn.Name = "statusColumn";
            this.statusColumn.ReadOnly = true;
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.backButton.Location = new System.Drawing.Point(1074, 38);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 38);
            this.backButton.TabIndex = 3;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // addInvestmentButton
            // 
            this.addInvestmentButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.addInvestmentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addInvestmentButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.addInvestmentButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.addInvestmentButton.Location = new System.Drawing.Point(900, 118);
            this.addInvestmentButton.Name = "addInvestmentButton";
            this.addInvestmentButton.Size = new System.Drawing.Size(275, 42);
            this.addInvestmentButton.TabIndex = 4;
            this.addInvestmentButton.Text = "Add / remove investment";
            this.addInvestmentButton.UseVisualStyleBackColor = false;
            this.addInvestmentButton.Click += new System.EventHandler(this.AddInvestmentButton_Click);
            // 
            // Form15
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(190)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1280, 769);
            this.Controls.Add(this.addInvestmentButton);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.membershipsGrid);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form15";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Communities I joined";
            ((System.ComponentModel.ISupportInitialize)(this.membershipsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.DataGridView membershipsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn communityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn joinedDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusColumn;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button addInvestmentButton;
    }
}
