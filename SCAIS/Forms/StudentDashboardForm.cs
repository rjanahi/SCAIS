using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SCAIS.Forms
{
    /// <summary>
    /// Student home screen. One tab per student use case:
    ///  - Academic Record: completed / in-progress / pending courses (Track Course Status)
    ///  - Eligible Courses: courses whose prerequisites and corequisites are met; tick and submit
    ///  - My Course Plan: plan status, approved courses and the adviser's remarks
    ///  - Notifications: messages created by the Observer pattern when the plan status changes
    /// All data comes from the Student object (team domain classes), never from the form itself.
    /// </summary>
    public partial class StudentDashboardForm : DashboardBaseForm
    {
        private readonly Student student;

        public StudentDashboardForm(Student student)
        {
            InitializeComponent();
            this.student = student;
            ShowSignedInUser("Student", student);

            UiStyle.SetupGrid(gridRecord, "Course", "Grade", "Status");
            UiStyle.SetupGrid(gridEligible, "Course Code", "Title", "Credits", "Type", "Warning");
            UiStyle.AddSelectColumn(gridEligible);
            UiStyle.SetupGrid(gridApproved, "Course Code", "Title", "Credits", "Recommended by adviser");

            cboStatusFilter.SelectedIndex = 0; // "All courses" - also triggers LoadAcademicRecord()
            LoadEligibleCourses();
            LoadCoursePlan();
            LoadNotifications();
        }

        // ------------------------------------------------------------------
        // Academic Record tab
        // ------------------------------------------------------------------

        /// <summary>Fills the record grid, showing only the status picked in the filter box.</summary>
        private void LoadAcademicRecord()
        {
            gridRecord.Rows.Clear();
            bool showAll = cboStatusFilter.SelectedIndex <= 0;

            foreach (Enrollment enrollment in UiStyle.OrEmpty(student.ViewCourseStatus()))
            {
                if (enrollment == null)
                {
                    continue;
                }

                if (showAll || string.Equals(enrollment.Status, cboStatusFilter.Text, StringComparison.OrdinalIgnoreCase))
                {
                    // TODO(Reem): add Course Code / Title / Credits / Semester columns once Course and
                    // Semester expose public properties (read via enrollment.m_CourseOffering.m_Course).
                    gridRecord.Rows.Add("", enrollment.Grade, enrollment.Status);
                }
            }
        }

        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAcademicRecord();
        }

        // ------------------------------------------------------------------
        // Eligible Courses tab
        // ------------------------------------------------------------------

        /// <summary>Lists the courses the student may take next semester.</summary>
        private void LoadEligibleCourses()
        {
            gridEligible.Rows.Clear();
            EligibilityChecker checker = new EligibilityChecker();

            foreach (Course course in UiStyle.OrEmpty(student.ViewEligibleCourses()))
            {
                if (course == null)
                {
                    continue;
                }

                string warning = checker.GetWarning(student, course);
                // TODO(Reem): Course needs public properties (CourseCode, Title, CreditHours) and a course type.
                gridEligible.Rows.Add(false, "", "", "", "", warning);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Commit the tick box the user just clicked, otherwise its value is not saved yet.
            gridEligible.EndEdit();

            List<DataGridViewRow> selected = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in gridEligible.Rows)
            {
                if (Convert.ToBoolean(row.Cells["colSelect"].Value))
                {
                    selected.Add(row);
                }
            }

            if (selected.Count == 0)
            {
                MessageBox.Show("Tick at least one course before submitting.", "Nothing selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Observer pattern: both notifiers are told automatically when the plan status changes.
            CoursePlan plan = new CoursePlan();
            plan.Attach(new StudentNotifier());
            plan.Attach(new AdviserNotifier());

            // TODO(Reem): CoursePlan needs a way to add the selected courses (e.g. AddItem(Course)).
            student.SubmitCoursePlan(plan);

            MessageBox.Show("Your course plan was submitted to your adviser.", "Submitted",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadCoursePlan();
            LoadNotifications();
        }

        // ------------------------------------------------------------------
        // My Course Plan tab
        // ------------------------------------------------------------------

        /// <summary>Shows the latest plan's status, its courses and the adviser's remarks.</summary>
        private void LoadCoursePlan()
        {
            CoursePlan plan = student.ViewApprovedCourses();
            string status = plan == null ? null : plan.GetStatus();
            lblPlanStatus.Text = string.IsNullOrEmpty(status) ? "No plan submitted yet" : status;

            gridApproved.Rows.Clear();
            // TODO(Reem): fill gridApproved from the plan's CoursePlanItem(s) once Course exposes its properties.

            string remarks = student.ViewAdviserRemarks();
            txtRemarks.Text = string.IsNullOrEmpty(remarks) ? "No remarks from your adviser yet." : remarks;
        }

        // ------------------------------------------------------------------
        // Notifications tab
        // ------------------------------------------------------------------

        private void LoadNotifications()
        {
            lstNotifications.Items.Clear();
            foreach (Notification notification in UiStyle.OrEmpty(student.ViewNotifications()))
            {
                // TODO(Reem): Notification needs a public Message property (and DateSent) to show the text.
                lstNotifications.Items.Add("New notification");
            }

            if (lstNotifications.Items.Count == 0)
            {
                lstNotifications.Items.Add("No notifications.");
            }
        }
    }
}
