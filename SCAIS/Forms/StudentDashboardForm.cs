using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SCAIS.Reports;

namespace SCAIS.Forms
{
    /// <summary>
    /// Student home screen. One tab per student use case:
    ///  - Academic Record: completed / in-progress / pending courses (Track Course Status)
    ///  - Eligible Courses: courses whose prerequisites and corequisites are met; tick and submit
    ///  - My Course Plan: plan status, its courses and the adviser's remarks
    ///  - Notifications: messages created by the Observer pattern when the plan status changes
    /// All data comes from the Student object (domain layer), never from SQL in the form.
    /// </summary>
    public partial class StudentDashboardForm : DashboardBaseForm
    {
        private readonly Student student;
        private List<Enrollment> record = new List<Enrollment>();

        public StudentDashboardForm(Student student)
        {
            InitializeComponent();
            this.student = student;
            ShowSignedInUser("Student", student);

            UiStyle.SetupGrid(gridRecord, "Course Code", "Title", "Credits", "Grade", "Status");
            UiStyle.SetupGrid(gridEligible, "Course Code", "Title", "Credits", "Note");
            UiStyle.AddSelectColumn(gridEligible);
            UiStyle.SetupGrid(gridApproved, "Course Code", "Title", "Credits", "Recommended by adviser");

            RefreshAll();
        }

        /// <summary>Reloads every tab from the database.</summary>
        private void RefreshAll()
        {
            UiStyle.Run(this, () =>
            {
                record = UiStyle.OrEmpty(student.ViewCourseStatus());
                if (cboStatusFilter.SelectedIndex < 0)
                {
                    cboStatusFilter.SelectedIndex = 0; // "All courses" - triggers ShowAcademicRecord()
                }
                else
                {
                    ShowAcademicRecord();
                }

                LoadEligibleCourses();
                LoadCoursePlan();
                LoadNotifications();
            });
        }

        // ------------------------------------------------------------------
        // Academic Record tab
        // ------------------------------------------------------------------

        /// <summary>Fills the record grid, showing only the status picked in the filter box.</summary>
        private void ShowAcademicRecord()
        {
            gridRecord.Rows.Clear();
            bool showAll = cboStatusFilter.SelectedIndex <= 0;

            foreach (Enrollment enrollment in record)
            {
                if (enrollment == null)
                {
                    continue;
                }

                // GroupOf turns database values such as "In-Progress" into the filter's "In Progress".
                string group = EnrollmentReport.GroupOf(enrollment);
                if (showAll || group == cboStatusFilter.Text)
                {
                    Course course = enrollment.m_CourseOffering.m_Course;
                    gridRecord.Rows.Add(course.CourseCode, course.Title, course.CreditHours,
                        enrollment.Grade ?? "", group);
                }
            }
        }

        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowAcademicRecord();
        }

        // ------------------------------------------------------------------
        // Eligible Courses tab
        // ------------------------------------------------------------------

        /// <summary>Lists the courses the student may take next semester.</summary>
        private void LoadEligibleCourses()
        {
            gridEligible.Rows.Clear();

            foreach (Course course in UiStyle.OrEmpty(student.ViewEligibleCourses()))
            {
                int row = gridEligible.Rows.Add(false, course.CourseCode, course.Title, course.CreditHours,
                    CorequisiteNote(course));
                gridEligible.Rows[row].Tag = course; // remember which Course this row shows
            }

            btnSubmit.Enabled = gridEligible.Rows.Count > 0;
        }

        /// <summary>Tells the student which courses must go in the same plan as this one.</summary>
        private string CorequisiteNote(Course course)
        {
            List<string> needed = new List<string>();
            foreach (Course coreq in course.GetCorequisites())
            {
                if (!HasPassed(coreq.CourseId))
                {
                    needed.Add(coreq.CourseCode);
                }
            }

            return needed.Count == 0 ? "" : "Take together with " + string.Join(", ", needed);
        }

        private bool HasPassed(int courseId)
        {
            foreach (Enrollment enrollment in record)
            {
                if (enrollment.IsPassed() && enrollment.m_CourseOffering.m_Course.CourseId == courseId)
                {
                    return true;
                }
            }
            return false;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Commit the tick box the user just clicked, otherwise its value is not saved yet.
            gridEligible.EndEdit();

            CoursePlan plan = new CoursePlan();
            foreach (DataGridViewRow row in gridEligible.Rows)
            {
                if (Convert.ToBoolean(row.Cells["colSelect"].Value))
                {
                    plan.AddItem(new CoursePlanItem { m_Course = (Course)row.Tag });
                }
            }

            if (plan.Items.Count == 0)
            {
                MessageBox.Show("Tick at least one course before submitting.", "Nothing selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Observer pattern: both notifiers are told automatically when the plan status changes.
            plan.Attach(new StudentNotifier());
            plan.Attach(new AdviserNotifier());

            bool submitted = UiStyle.Run(this, () => student.SubmitCoursePlan(plan));
            if (!submitted)
            {
                return;
            }

            MessageBox.Show("Your course plan was submitted to your adviser.", "Submitted",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshAll();
            tabMain.SelectedTab = tabPlan;
        }

        // ------------------------------------------------------------------
        // My Course Plan tab
        // ------------------------------------------------------------------

        /// <summary>Shows the latest plan's status, its courses and the adviser's remarks.</summary>
        private void LoadCoursePlan()
        {
            CoursePlan plan = student.ViewApprovedCourses();
            lblPlanStatus.Text = plan == null ? "No plan submitted yet" : plan.GetStatus();

            gridApproved.Rows.Clear();
            if (plan != null)
            {
                foreach (CoursePlanItem item in plan.Items)
                {
                    gridApproved.Rows.Add(item.m_Course.CourseCode, item.m_Course.Title,
                        item.m_Course.CreditHours, item.IsRecommended ? "Yes" : "No");
                }
            }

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
                string prefix = notification.IsRead ? "" : "[New] ";
                lstNotifications.Items.Add(prefix + notification.GetMessage());
            }

            if (lstNotifications.Items.Count == 0)
            {
                lstNotifications.Items.Add("No notifications.");
            }
        }
    }
}
