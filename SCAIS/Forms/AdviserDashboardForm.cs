using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SCAIS.Reports;

namespace SCAIS.Forms
{
    /// <summary>
    /// Adviser home screen. The adviser picks an advisee on the left; the tabs on the
    /// right then show that student's:
    ///  - Academic History (and specialization)
    ///  - Recommended Courses (eligible courses from EligibilityChecker)
    ///  - Plan Review: approve or modify the submitted course plan with remarks
    ///  - Reports: course progression and grade summary reports (any ICourseReport)
    /// The tabs stay disabled until an advisee is selected.
    /// </summary>
    public partial class AdviserDashboardForm : DashboardBaseForm
    {
        private readonly Adviser adviser;
        private Student selectedStudent;

        public AdviserDashboardForm(Adviser adviser)
        {
            InitializeComponent();
            this.adviser = adviser;
            ShowSignedInUser("Adviser", adviser);

            UiStyle.SetupGrid(gridHistory, "Course", "Grade", "Status");
            UiStyle.SetupGrid(gridRecommended, "Course Code", "Title", "Credits", "Type");
            UiStyle.SetupGrid(gridPlan, "Course Code", "Title", "Credits", "Recommended");
            UiStyle.SetupGrid(gridReport); // columns come from the chosen report's table

            // Every report implements ICourseReport, so the picker can hold any of them.
            cboReport.DisplayMember = "Title";
            cboReport.Items.Add(new CourseProgressionReport());
            cboReport.Items.Add(new GradeSummaryReport());
            cboReport.SelectedIndex = 0;

            // The advisee list shows each Student's FullName property.
            lstAdvisees.DisplayMember = "FullName";

            tabMain.Enabled = false;
            LoadAdvisees();
        }

        // ------------------------------------------------------------------
        // Advisee list
        // ------------------------------------------------------------------

        private void LoadAdvisees()
        {
            lstAdvisees.Items.Clear();
            foreach (Student student in UiStyle.OrEmpty(adviser.ViewAssignedAdvisees()))
            {
                if (student != null)
                {
                    lstAdvisees.Items.Add(student);
                }
            }
        }

        private void lstAdvisees_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedStudent = lstAdvisees.SelectedItem as Student;
            tabMain.Enabled = selectedStudent != null;
            if (selectedStudent == null)
            {
                return;
            }

            LoadHistory();
            LoadRecommendations();
            LoadPlanForReview();
            ClearReport();
        }

        // ------------------------------------------------------------------
        // Academic History tab
        // ------------------------------------------------------------------

        private void LoadHistory()
        {
            gridHistory.Rows.Clear();
            foreach (Enrollment enrollment in UiStyle.OrEmpty(adviser.ViewAdviseeHistory(selectedStudent)))
            {
                if (enrollment != null)
                {
                    // TODO(Reem): course code/title column once Course exposes its properties.
                    gridHistory.Rows.Add("", enrollment.Grade, enrollment.Status);
                }
            }

            // TODO(Reem): Specialization needs a public Name property.
            lblSpecialization.Text = "Specialization: -";
        }

        // ------------------------------------------------------------------
        // Recommended Courses tab
        // ------------------------------------------------------------------

        private void LoadRecommendations()
        {
            gridRecommended.Rows.Clear();
            foreach (Course course in UiStyle.OrEmpty(adviser.RecommendCourses(selectedStudent)))
            {
                if (course != null)
                {
                    // TODO(Reem): Course properties needed to fill the columns.
                    gridRecommended.Rows.Add("", "", "", "");
                }
            }
        }

        // ------------------------------------------------------------------
        // Plan Review tab
        // ------------------------------------------------------------------

        /// <summary>Loads the student's current plan so the adviser can approve or modify it.</summary>
        private CoursePlan CurrentPlan()
        {
            // TODO(Reem/Fatima): load the student's latest submitted plan from the database.
            return selectedStudent.ViewApprovedCourses();
        }

        private void LoadPlanForReview()
        {
            CoursePlan plan = CurrentPlan();
            string status = plan == null ? null : plan.GetStatus();
            lblPlanStatus.Text = string.IsNullOrEmpty(status) ? "No plan submitted" : status;
            gridPlan.Rows.Clear();
            txtRemarks.Clear();
        }

        /// <summary>True if the student has a plan the adviser can act on; otherwise tells the adviser why not.</summary>
        private bool HasPlanToReview(CoursePlan plan)
        {
            if (plan != null && !string.IsNullOrEmpty(plan.GetStatus()))
            {
                return true;
            }

            MessageBox.Show("This student has not submitted a course plan yet.", "No plan",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            CoursePlan plan = CurrentPlan();
            if (!HasPlanToReview(plan))
            {
                return;
            }

            adviser.ApproveCoursePlan(plan, txtRemarks.Text.Trim());
            MessageBox.Show("Course plan approved. The student has been notified.", "Approved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPlanForReview();
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            CoursePlan plan = CurrentPlan();
            if (!HasPlanToReview(plan))
            {
                return;
            }

            string remarks = txtRemarks.Text.Trim();
            if (remarks.Length == 0)
            {
                MessageBox.Show("Add remarks explaining what the student should change.", "Remarks needed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRemarks.Focus();
                return;
            }

            adviser.ModifyCoursePlan(plan, remarks);
            MessageBox.Show("Course plan sent back with your remarks.", "Plan modified",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPlanForReview();
        }

        // ------------------------------------------------------------------
        // Reports tab
        // ------------------------------------------------------------------

        /// <summary>
        /// Runs the report picked in the list for the selected advisee.
        /// The screen does not know which report it is: it just calls Build() on the
        /// ICourseReport, and each report class produces its own table (polymorphism).
        /// </summary>
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            ICourseReport report = cboReport.SelectedItem as ICourseReport;
            if (report == null || selectedStudent == null)
            {
                return;
            }

            ReportResult result = report.Build(selectedStudent, adviser.ViewAdviseeHistory(selectedStudent));
            ClearReport();
            gridReport.DataSource = result.Table;
            lblReportSummary.Text = result.Summary;
        }

        /// <summary>
        /// Empties the report grid. The old columns must be removed too, otherwise the grid
        /// keeps columns from the previous report and shows the next one in the wrong order.
        /// </summary>
        private void ClearReport()
        {
            gridReport.DataSource = null;
            gridReport.Columns.Clear();
            lblReportSummary.Text = "";
        }
    }
}
