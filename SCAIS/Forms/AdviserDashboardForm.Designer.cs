namespace SCAIS.Forms
{
    partial class AdviserDashboardForm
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
            this.pnlAdvisees = new System.Windows.Forms.Panel();
            this.lstAdvisees = new System.Windows.Forms.ListBox();
            this.lblAdvisees = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.gridHistory = new System.Windows.Forms.DataGridView();
            this.lblSpecialization = new System.Windows.Forms.Label();
            this.tabRecommend = new System.Windows.Forms.TabPage();
            this.gridRecommended = new System.Windows.Forms.DataGridView();
            this.lblRecommendHint = new System.Windows.Forms.Label();
            this.tabPlanReview = new System.Windows.Forms.TabPage();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnModify = new System.Windows.Forms.Button();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.gridPlan = new System.Windows.Forms.DataGridView();
            this.lblPlanStatus = new System.Windows.Forms.Label();
            this.lblPlanStatusCaption = new System.Windows.Forms.Label();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.gridReport = new System.Windows.Forms.DataGridView();
            this.lblReportSummary = new System.Windows.Forms.Label();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.cboReport = new System.Windows.Forms.ComboBox();
            this.lblReportPick = new System.Windows.Forms.Label();
            this.contentPanel.SuspendLayout();
            this.pnlAdvisees.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).BeginInit();
            this.tabRecommend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecommended)).BeginInit();
            this.tabPlanReview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPlan)).BeginInit();
            this.tabReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).BeginInit();
            this.SuspendLayout();
            //
            // contentPanel
            //
            this.contentPanel.Controls.Add(this.tabMain);
            this.contentPanel.Controls.Add(this.pnlAdvisees);
            //
            // pnlAdvisees
            //
            this.pnlAdvisees.Controls.Add(this.lstAdvisees);
            this.pnlAdvisees.Controls.Add(this.lblAdvisees);
            this.pnlAdvisees.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAdvisees.Location = new System.Drawing.Point(8, 8);
            this.pnlAdvisees.Name = "pnlAdvisees";
            this.pnlAdvisees.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlAdvisees.Size = new System.Drawing.Size(240, 525);
            this.pnlAdvisees.TabIndex = 0;
            //
            // lblAdvisees
            //
            this.lblAdvisees.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAdvisees.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdvisees.Location = new System.Drawing.Point(0, 0);
            this.lblAdvisees.Name = "lblAdvisees";
            this.lblAdvisees.Size = new System.Drawing.Size(232, 28);
            this.lblAdvisees.TabIndex = 0;
            this.lblAdvisees.Text = "My advisees";
            this.lblAdvisees.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lstAdvisees
            //
            this.lstAdvisees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstAdvisees.IntegralHeight = false;
            this.lstAdvisees.ItemHeight = 15;
            this.lstAdvisees.Location = new System.Drawing.Point(0, 28);
            this.lstAdvisees.Name = "lstAdvisees";
            this.lstAdvisees.Size = new System.Drawing.Size(232, 497);
            this.lstAdvisees.TabIndex = 1;
            this.lstAdvisees.SelectedIndexChanged += new System.EventHandler(this.lstAdvisees_SelectedIndexChanged);
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabHistory);
            this.tabMain.Controls.Add(this.tabRecommend);
            this.tabMain.Controls.Add(this.tabPlanReview);
            this.tabMain.Controls.Add(this.tabReports);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(248, 8);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(728, 525);
            this.tabMain.TabIndex = 1;
            //
            // tabHistory
            //
            this.tabHistory.Controls.Add(this.gridHistory);
            this.tabHistory.Controls.Add(this.lblSpecialization);
            this.tabHistory.Location = new System.Drawing.Point(4, 24);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Size = new System.Drawing.Size(720, 497);
            this.tabHistory.TabIndex = 0;
            this.tabHistory.Text = "Academic History";
            this.tabHistory.UseVisualStyleBackColor = true;
            //
            // lblSpecialization
            //
            this.lblSpecialization.AutoSize = true;
            this.lblSpecialization.Location = new System.Drawing.Point(12, 15);
            this.lblSpecialization.Name = "lblSpecialization";
            this.lblSpecialization.Size = new System.Drawing.Size(92, 15);
            this.lblSpecialization.TabIndex = 0;
            this.lblSpecialization.Text = "Specialization: -";
            //
            // gridHistory
            //
            this.gridHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridHistory.Location = new System.Drawing.Point(12, 44);
            this.gridHistory.Name = "gridHistory";
            this.gridHistory.Size = new System.Drawing.Size(696, 440);
            this.gridHistory.TabIndex = 1;
            //
            // tabRecommend
            //
            this.tabRecommend.Controls.Add(this.gridRecommended);
            this.tabRecommend.Controls.Add(this.lblRecommendHint);
            this.tabRecommend.Location = new System.Drawing.Point(4, 24);
            this.tabRecommend.Name = "tabRecommend";
            this.tabRecommend.Size = new System.Drawing.Size(720, 497);
            this.tabRecommend.TabIndex = 1;
            this.tabRecommend.Text = "Recommended Courses";
            this.tabRecommend.UseVisualStyleBackColor = true;
            //
            // lblRecommendHint
            //
            this.lblRecommendHint.AutoSize = true;
            this.lblRecommendHint.Location = new System.Drawing.Point(12, 15);
            this.lblRecommendHint.Name = "lblRecommendHint";
            this.lblRecommendHint.Size = new System.Drawing.Size(430, 15);
            this.lblRecommendHint.TabIndex = 0;
            this.lblRecommendHint.Text = "Courses this student can take next semester (prerequisites and corequisites met).";
            //
            // gridRecommended
            //
            this.gridRecommended.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridRecommended.Location = new System.Drawing.Point(12, 44);
            this.gridRecommended.Name = "gridRecommended";
            this.gridRecommended.Size = new System.Drawing.Size(696, 440);
            this.gridRecommended.TabIndex = 1;
            //
            // tabPlanReview
            //
            this.tabPlanReview.Controls.Add(this.btnApprove);
            this.tabPlanReview.Controls.Add(this.btnModify);
            this.tabPlanReview.Controls.Add(this.txtRemarks);
            this.tabPlanReview.Controls.Add(this.lblRemarks);
            this.tabPlanReview.Controls.Add(this.gridPlan);
            this.tabPlanReview.Controls.Add(this.lblPlanStatus);
            this.tabPlanReview.Controls.Add(this.lblPlanStatusCaption);
            this.tabPlanReview.Location = new System.Drawing.Point(4, 24);
            this.tabPlanReview.Name = "tabPlanReview";
            this.tabPlanReview.Size = new System.Drawing.Size(720, 497);
            this.tabPlanReview.TabIndex = 2;
            this.tabPlanReview.Text = "Plan Review";
            this.tabPlanReview.UseVisualStyleBackColor = true;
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
            // gridPlan
            //
            this.gridPlan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridPlan.Location = new System.Drawing.Point(12, 44);
            this.gridPlan.Name = "gridPlan";
            this.gridPlan.Size = new System.Drawing.Size(696, 280);
            this.gridPlan.TabIndex = 2;
            //
            // lblRemarks
            //
            this.lblRemarks.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Location = new System.Drawing.Point(12, 334);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(80, 15);
            this.lblRemarks.TabIndex = 3;
            this.lblRemarks.Text = "Your remarks:";
            //
            // txtRemarks
            //
            this.txtRemarks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRemarks.Location = new System.Drawing.Point(12, 354);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(696, 84);
            this.txtRemarks.TabIndex = 4;
            //
            // btnModify
            //
            this.btnModify.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModify.Location = new System.Drawing.Point(456, 452);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(120, 30);
            this.btnModify.TabIndex = 5;
            this.btnModify.Text = "Modify plan";
            this.btnModify.UseVisualStyleBackColor = true;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            //
            // btnApprove
            //
            this.btnApprove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApprove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(56)))), ((int)(((byte)(100)))));
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.ForeColor = System.Drawing.Color.White;
            this.btnApprove.Location = new System.Drawing.Point(588, 452);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(120, 30);
            this.btnApprove.TabIndex = 6;
            this.btnApprove.Text = "Approve plan";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            //
            // tabReports
            //
            this.tabReports.Controls.Add(this.lblReportSummary);
            this.tabReports.Controls.Add(this.gridReport);
            this.tabReports.Controls.Add(this.btnGenerateReport);
            this.tabReports.Controls.Add(this.cboReport);
            this.tabReports.Controls.Add(this.lblReportPick);
            this.tabReports.Location = new System.Drawing.Point(4, 24);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(720, 497);
            this.tabReports.TabIndex = 3;
            this.tabReports.Text = "Reports";
            this.tabReports.UseVisualStyleBackColor = true;
            //
            // lblReportPick
            //
            this.lblReportPick.AutoSize = true;
            this.lblReportPick.Location = new System.Drawing.Point(12, 18);
            this.lblReportPick.Name = "lblReportPick";
            this.lblReportPick.Size = new System.Drawing.Size(45, 15);
            this.lblReportPick.TabIndex = 0;
            this.lblReportPick.Text = "Report:";
            //
            // cboReport
            //
            this.cboReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReport.Location = new System.Drawing.Point(64, 14);
            this.cboReport.Name = "cboReport";
            this.cboReport.Size = new System.Drawing.Size(220, 23);
            this.cboReport.TabIndex = 1;
            //
            // btnGenerateReport
            //
            this.btnGenerateReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(56)))), ((int)(((byte)(100)))));
            this.btnGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(296, 11);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(120, 29);
            this.btnGenerateReport.TabIndex = 2;
            this.btnGenerateReport.Text = "Generate";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            //
            // gridReport
            //
            this.gridReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridReport.Location = new System.Drawing.Point(12, 52);
            this.gridReport.Name = "gridReport";
            this.gridReport.Size = new System.Drawing.Size(696, 400);
            this.gridReport.TabIndex = 3;
            //
            // lblReportSummary
            //
            this.lblReportSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblReportSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblReportSummary.Location = new System.Drawing.Point(12, 460);
            this.lblReportSummary.Name = "lblReportSummary";
            this.lblReportSummary.Size = new System.Drawing.Size(696, 24);
            this.lblReportSummary.TabIndex = 4;
            this.lblReportSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // AdviserDashboardForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 601);
            this.Name = "AdviserDashboardForm";
            this.Text = "SCAIS - Adviser Dashboard";
            this.contentPanel.ResumeLayout(false);
            this.pnlAdvisees.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tabHistory.ResumeLayout(false);
            this.tabHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).EndInit();
            this.tabRecommend.ResumeLayout(false);
            this.tabRecommend.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecommended)).EndInit();
            this.tabPlanReview.ResumeLayout(false);
            this.tabPlanReview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPlan)).EndInit();
            this.tabReports.ResumeLayout(false);
            this.tabReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlAdvisees;
        private System.Windows.Forms.Label lblAdvisees;
        private System.Windows.Forms.ListBox lstAdvisees;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.Label lblSpecialization;
        private System.Windows.Forms.DataGridView gridHistory;
        private System.Windows.Forms.TabPage tabRecommend;
        private System.Windows.Forms.Label lblRecommendHint;
        private System.Windows.Forms.DataGridView gridRecommended;
        private System.Windows.Forms.TabPage tabPlanReview;
        private System.Windows.Forms.Label lblPlanStatusCaption;
        private System.Windows.Forms.Label lblPlanStatus;
        private System.Windows.Forms.DataGridView gridPlan;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnModify;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.Label lblReportPick;
        private System.Windows.Forms.ComboBox cboReport;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.DataGridView gridReport;
        private System.Windows.Forms.Label lblReportSummary;
    }
}
