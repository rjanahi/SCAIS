namespace SCAIS.Forms
{
    partial class StudentDashboardForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabRecord = new System.Windows.Forms.TabPage();
            this.gridRecord = new System.Windows.Forms.DataGridView();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.tabEligible = new System.Windows.Forms.TabPage();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.gridEligible = new System.Windows.Forms.DataGridView();
            this.lblEligibleHint = new System.Windows.Forms.Label();
            this.tabPlan = new System.Windows.Forms.TabPage();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.gridApproved = new System.Windows.Forms.DataGridView();
            this.lblPlanStatus = new System.Windows.Forms.Label();
            this.lblPlanStatusCaption = new System.Windows.Forms.Label();
            this.tabNotifications = new System.Windows.Forms.TabPage();
            this.lstNotifications = new System.Windows.Forms.ListBox();
            this.contentPanel.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabRecord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecord)).BeginInit();
            this.tabEligible.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEligible)).BeginInit();
            this.tabPlan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridApproved)).BeginInit();
            this.tabNotifications.SuspendLayout();
            this.SuspendLayout();
            //
            // contentPanel
            //
            this.contentPanel.Controls.Add(this.tabMain);
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabRecord);
            this.tabMain.Controls.Add(this.tabEligible);
            this.tabMain.Controls.Add(this.tabPlan);
            this.tabMain.Controls.Add(this.tabNotifications);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(8, 8);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(968, 525);
            this.tabMain.TabIndex = 0;
            //
            // tabRecord
            //
            this.tabRecord.Controls.Add(this.gridRecord);
            this.tabRecord.Controls.Add(this.cboStatusFilter);
            this.tabRecord.Controls.Add(this.lblFilter);
            this.tabRecord.Location = new System.Drawing.Point(4, 24);
            this.tabRecord.Name = "tabRecord";
            this.tabRecord.Size = new System.Drawing.Size(960, 497);
            this.tabRecord.TabIndex = 0;
            this.tabRecord.Text = "Academic Record";
            this.tabRecord.UseVisualStyleBackColor = true;
            //
            // lblFilter
            //
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(12, 15);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(39, 15);
            this.lblFilter.TabIndex = 0;
            this.lblFilter.Text = "Show:";
            //
            // cboStatusFilter
            //
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.Items.AddRange(new object[] {
            "All courses",
            "Completed",
            "In Progress",
            "Pending"});
            this.cboStatusFilter.Location = new System.Drawing.Point(58, 11);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(160, 23);
            this.cboStatusFilter.TabIndex = 1;
            this.cboStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cboStatusFilter_SelectedIndexChanged);
            //
            // gridRecord
            //
            this.gridRecord.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridRecord.Location = new System.Drawing.Point(12, 44);
            this.gridRecord.Name = "gridRecord";
            this.gridRecord.Size = new System.Drawing.Size(936, 440);
            this.gridRecord.TabIndex = 2;
            //
            // tabEligible
            //
            this.tabEligible.Controls.Add(this.btnSubmit);
            this.tabEligible.Controls.Add(this.gridEligible);
            this.tabEligible.Controls.Add(this.lblEligibleHint);
            this.tabEligible.Location = new System.Drawing.Point(4, 24);
            this.tabEligible.Name = "tabEligible";
            this.tabEligible.Size = new System.Drawing.Size(960, 497);
            this.tabEligible.TabIndex = 1;
            this.tabEligible.Text = "Eligible Courses";
            this.tabEligible.UseVisualStyleBackColor = true;
            //
            // lblEligibleHint
            //
            this.lblEligibleHint.AutoSize = true;
            this.lblEligibleHint.Location = new System.Drawing.Point(12, 15);
            this.lblEligibleHint.Name = "lblEligibleHint";
            this.lblEligibleHint.Size = new System.Drawing.Size(420, 15);
            this.lblEligibleHint.TabIndex = 0;
            this.lblEligibleHint.Text = "Tick the courses you want next semester, then submit them to your adviser.";
            //
            // gridEligible
            //
            this.gridEligible.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridEligible.Location = new System.Drawing.Point(12, 44);
            this.gridEligible.Name = "gridEligible";
            this.gridEligible.Size = new System.Drawing.Size(936, 400);
            this.gridEligible.TabIndex = 1;
            //
            // btnSubmit
            //
            this.btnSubmit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(56)))), ((int)(((byte)(100)))));
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(788, 454);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(160, 30);
            this.btnSubmit.TabIndex = 2;
            this.btnSubmit.Text = "Submit to adviser";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            //
            // tabPlan
            //
            this.tabPlan.Controls.Add(this.txtRemarks);
            this.tabPlan.Controls.Add(this.lblRemarks);
            this.tabPlan.Controls.Add(this.gridApproved);
            this.tabPlan.Controls.Add(this.lblPlanStatus);
            this.tabPlan.Controls.Add(this.lblPlanStatusCaption);
            this.tabPlan.Location = new System.Drawing.Point(4, 24);
            this.tabPlan.Name = "tabPlan";
            this.tabPlan.Size = new System.Drawing.Size(960, 497);
            this.tabPlan.TabIndex = 2;
            this.tabPlan.Text = "My Course Plan";
            this.tabPlan.UseVisualStyleBackColor = true;
            //
            // lblPlanStatusCaption
            //
            this.lblPlanStatusCaption.AutoSize = true;
            this.lblPlanStatusCaption.Location = new System.Drawing.Point(12, 15);
            this.lblPlanStatusCaption.Name = "lblPlanStatusCaption";
            this.lblPlanStatusCaption.Size = new System.Drawing.Size(68, 15);
            this.lblPlanStatusCaption.TabIndex = 0;
            this.lblPlanStatusCaption.Text = "Plan status:";
            //
            // lblPlanStatus
            //
            this.lblPlanStatus.AutoSize = true;
            this.lblPlanStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPlanStatus.Location = new System.Drawing.Point(86, 15);
            this.lblPlanStatus.Name = "lblPlanStatus";
            this.lblPlanStatus.Size = new System.Drawing.Size(14, 15);
            this.lblPlanStatus.TabIndex = 1;
            this.lblPlanStatus.Text = "-";
            //
            // gridApproved
            //
            this.gridApproved.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridApproved.Location = new System.Drawing.Point(12, 44);
            this.gridApproved.Name = "gridApproved";
            this.gridApproved.Size = new System.Drawing.Size(936, 300);
            this.gridApproved.TabIndex = 2;
            //
            // lblRemarks
            //
            this.lblRemarks.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Location = new System.Drawing.Point(12, 356);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(98, 15);
            this.lblRemarks.TabIndex = 3;
            this.lblRemarks.Text = "Adviser remarks:";
            //
            // txtRemarks
            //
            this.txtRemarks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRemarks.BackColor = System.Drawing.Color.White;
            this.txtRemarks.Location = new System.Drawing.Point(12, 376);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ReadOnly = true;
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(936, 108);
            this.txtRemarks.TabIndex = 4;
            //
            // tabNotifications
            //
            this.tabNotifications.Controls.Add(this.lstNotifications);
            this.tabNotifications.Location = new System.Drawing.Point(4, 24);
            this.tabNotifications.Name = "tabNotifications";
            this.tabNotifications.Padding = new System.Windows.Forms.Padding(12);
            this.tabNotifications.Size = new System.Drawing.Size(960, 497);
            this.tabNotifications.TabIndex = 3;
            this.tabNotifications.Text = "Notifications";
            this.tabNotifications.UseVisualStyleBackColor = true;
            //
            // lstNotifications
            //
            this.lstNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstNotifications.IntegralHeight = false;
            this.lstNotifications.ItemHeight = 15;
            this.lstNotifications.Location = new System.Drawing.Point(12, 12);
            this.lstNotifications.Name = "lstNotifications";
            this.lstNotifications.Size = new System.Drawing.Size(936, 473);
            this.lstNotifications.TabIndex = 0;
            //
            // StudentDashboardForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 601);
            this.Name = "StudentDashboardForm";
            this.Text = "SCAIS - Student Dashboard";
            this.contentPanel.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tabRecord.ResumeLayout(false);
            this.tabRecord.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecord)).EndInit();
            this.tabEligible.ResumeLayout(false);
            this.tabEligible.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEligible)).EndInit();
            this.tabPlan.ResumeLayout(false);
            this.tabPlan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridApproved)).EndInit();
            this.tabNotifications.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabRecord;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.DataGridView gridRecord;
        private System.Windows.Forms.TabPage tabEligible;
        private System.Windows.Forms.Label lblEligibleHint;
        private System.Windows.Forms.DataGridView gridEligible;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.TabPage tabPlan;
        private System.Windows.Forms.Label lblPlanStatusCaption;
        private System.Windows.Forms.Label lblPlanStatus;
        private System.Windows.Forms.DataGridView gridApproved;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.TabPage tabNotifications;
        private System.Windows.Forms.ListBox lstNotifications;
    }
}
