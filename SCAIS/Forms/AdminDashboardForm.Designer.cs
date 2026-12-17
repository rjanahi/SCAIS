namespace SCAIS.Forms
{
    partial class AdminDashboardForm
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
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.tabCourses = new System.Windows.Forms.TabPage();
            this.tabAssign = new System.Windows.Forms.TabPage();
            this.tabOfferings = new System.Windows.Forms.TabPage();
            this.tabSpecializations = new System.Windows.Forms.TabPage();
            this.contentPanel.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.SuspendLayout();
            //
            // contentPanel
            //
            this.contentPanel.Controls.Add(this.tabMain);
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabUsers);
            this.tabMain.Controls.Add(this.tabCourses);
            this.tabMain.Controls.Add(this.tabAssign);
            this.tabMain.Controls.Add(this.tabOfferings);
            this.tabMain.Controls.Add(this.tabSpecializations);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(8, 8);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(968, 525);
            this.tabMain.TabIndex = 0;
            //
            // tabUsers
            //
            this.tabUsers.Location = new System.Drawing.Point(4, 24);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Size = new System.Drawing.Size(960, 497);
            this.tabUsers.TabIndex = 0;
            this.tabUsers.Text = "User Accounts";
            this.tabUsers.UseVisualStyleBackColor = true;
            //
            // tabCourses
            //
            this.tabCourses.Location = new System.Drawing.Point(4, 24);
            this.tabCourses.Name = "tabCourses";
            this.tabCourses.Size = new System.Drawing.Size(960, 497);
            this.tabCourses.TabIndex = 1;
            this.tabCourses.Text = "Course Catalog";
            this.tabCourses.UseVisualStyleBackColor = true;
            //
            // tabAssign
            //
            this.tabAssign.Location = new System.Drawing.Point(4, 24);
            this.tabAssign.Name = "tabAssign";
            this.tabAssign.Size = new System.Drawing.Size(960, 497);
            this.tabAssign.TabIndex = 2;
            this.tabAssign.Text = "Assign Advisees";
            this.tabAssign.UseVisualStyleBackColor = true;
            //
            // tabOfferings
            //
            this.tabOfferings.Location = new System.Drawing.Point(4, 24);
            this.tabOfferings.Name = "tabOfferings";
            this.tabOfferings.Size = new System.Drawing.Size(960, 497);
            this.tabOfferings.TabIndex = 3;
            this.tabOfferings.Text = "Semester Offerings";
            this.tabOfferings.UseVisualStyleBackColor = true;
            //
            // tabSpecializations
            //
            this.tabSpecializations.Location = new System.Drawing.Point(4, 24);
            this.tabSpecializations.Name = "tabSpecializations";
            this.tabSpecializations.Size = new System.Drawing.Size(960, 497);
            this.tabSpecializations.TabIndex = 4;
            this.tabSpecializations.Text = "Specializations & Curriculum";
            this.tabSpecializations.UseVisualStyleBackColor = true;
            //
            // AdminDashboardForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 601);
            this.Name = "AdminDashboardForm";
            this.Text = "SCAIS - Administrator Dashboard";
            this.contentPanel.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabCourses;
        private System.Windows.Forms.TabPage tabAssign;
        private System.Windows.Forms.TabPage tabOfferings;
        private System.Windows.Forms.TabPage tabSpecializations;
    }
}
