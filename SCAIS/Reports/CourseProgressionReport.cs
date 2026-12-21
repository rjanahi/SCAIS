using System.Collections.Generic;
using System.Data;

namespace SCAIS.Reports
{
    /// <summary>
    /// Report 1 - Course progression: every course on the student's record with its
    /// status group (Completed / In Progress / Pending), grade and whether it was passed,
    /// plus how many courses fall in each group.
    /// </summary>
    public class CourseProgressionReport : EnrollmentReport
    {
        public override string Title
        {
            get { return "Course progression"; }
        }

        protected override DataTable CreateTable()
        {
            DataTable table = new DataTable("CourseProgression");
            table.Columns.Add("Course");
            table.Columns.Add("Credits", typeof(int));
            table.Columns.Add("Status");
            table.Columns.Add("Grade");
            table.Columns.Add("Passed");
            return table;
        }

        protected override string Fill(DataTable table, List<Enrollment> enrollments)
        {
            int completed = 0, inProgress = 0, pending = 0, earnedCredits = 0;

            foreach (Enrollment enrollment in enrollments)
            {
                string group = StatusGroup(enrollment);
                if (group == Completed) completed++;
                else if (group == InProgress) inProgress++;
                else pending++;

                // Pass/fail comes from the domain class, not from the screen.
                string passed = group == Completed ? (enrollment.IsPassed() ? "Yes" : "No") : "-";
                if (enrollment.IsPassed()) earnedCredits += Credits(enrollment);
                table.Rows.Add(CourseName(enrollment), Credits(enrollment), group, enrollment.Grade ?? "", passed);
            }

            if (enrollments.Count == 0)
            {
                return "No courses on record for this student.";
            }

            return string.Format("{0} courses: {1} completed, {2} in progress, {3} pending. Credits earned: {4}.",
                enrollments.Count, completed, inProgress, pending, earnedCredits);
        }
    }
}
