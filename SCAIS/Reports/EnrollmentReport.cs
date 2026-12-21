using System;
using System.Collections.Generic;
using System.Data;

namespace SCAIS.Reports
{
    /// <summary>
    /// Base class for reports built from a student's enrollments.
    /// It does the work every report shares (skipping empty data, sorting enrollments into
    /// Completed / In Progress / Pending) and leaves the actual layout to each subclass
    /// through <see cref="CreateTable"/> and <see cref="Fill"/> (Template Method style).
    /// </summary>
    public abstract class EnrollmentReport : ICourseReport
    {
        public const string Completed = "Completed";
        public const string InProgress = "In Progress";
        public const string Pending = "Pending";

        public abstract string Title { get; }

        /// <summary>
        /// Same steps for every report: make the table, add rows for each valid enrollment,
        /// then let the subclass write the summary.
        /// </summary>
        public ReportResult Build(Student student, List<Enrollment> record)
        {
            DataTable table = CreateTable();
            List<Enrollment> enrollments = new List<Enrollment>();

            if (record != null)
            {
                foreach (Enrollment enrollment in record)
                {
                    if (enrollment != null)
                    {
                        enrollments.Add(enrollment);
                    }
                }
            }

            string summary = Fill(table, enrollments);
            return new ReportResult(table, summary);
        }

        /// <summary>Creates the empty table with this report's columns.</summary>
        protected abstract DataTable CreateTable();

        /// <summary>Adds this report's rows and returns its summary line.</summary>
        protected abstract string Fill(DataTable table, List<Enrollment> enrollments);

        /// <summary>
        /// Puts an enrollment status into one of the three groups the brief asks for.
        /// Anything not completed or in progress counts as pending (yet to be taken).
        /// </summary>
        protected static string StatusGroup(Enrollment enrollment)
        {
            string status = (enrollment.Status ?? "").Trim();

            if (status.Equals(Completed, StringComparison.OrdinalIgnoreCase))
            {
                return Completed;
            }

            if (status.Equals(InProgress, StringComparison.OrdinalIgnoreCase) ||
                status.Equals("In-Progress", StringComparison.OrdinalIgnoreCase) ||
                status.Equals("InProgress", StringComparison.OrdinalIgnoreCase) ||
                status.Equals("Enrolled", StringComparison.OrdinalIgnoreCase))
            {
                return InProgress;
            }

            return Pending;
        }

        /// <summary>The enrollment's course, read through Enrollment -> CourseOffering -> Course.</summary>
        protected static Course CourseOf(Enrollment enrollment)
        {
            return enrollment.m_CourseOffering == null ? null : enrollment.m_CourseOffering.m_Course;
        }

        /// <summary>Course code and title for a row, e.g. "IT6003 Programming 1".</summary>
        protected static string CourseName(Enrollment enrollment)
        {
            Course course = CourseOf(enrollment);
            return course == null ? "" : (course.CourseCode + " " + course.Title).Trim();
        }

        /// <summary>Credit hours of the enrollment's course (0 if unknown).</summary>
        protected static int Credits(Enrollment enrollment)
        {
            Course course = CourseOf(enrollment);
            return course == null ? 0 : course.CreditHours;
        }

        /// <summary>
        /// Groups the three status names the screens use, so the Student Dashboard filter
        /// and the reports agree ("In-Progress" in the database shows as "In Progress").
        /// </summary>
        public static string GroupOf(Enrollment enrollment)
        {
            return StatusGroup(enrollment);
        }
    }
}
