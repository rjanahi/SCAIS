using System;
using System.Collections.Generic;
using System.Data;

namespace SCAIS.Reports
{
    /// <summary>
    /// Report 2 - Grade summary: how many completed courses received each grade band (A-F,
    /// where A includes A+ and A-), the share of completed courses passed, and the grade
    /// point average weighted by credit hours.
    /// Helps the adviser see whether a student is ready for harder courses.
    /// </summary>
    public class GradeSummaryReport : EnrollmentReport
    {
        private static readonly string[] Grades = { "A", "B", "C", "D", "F" };

        public override string Title
        {
            get { return "Grade summary"; }
        }

        protected override DataTable CreateTable()
        {
            DataTable table = new DataTable("GradeSummary");
            table.Columns.Add("Grade band");
            table.Columns.Add("Courses", typeof(int));
            table.Columns.Add("Share of completed");
            return table;
        }

        protected override string Fill(DataTable table, List<Enrollment> enrollments)
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (string grade in Grades)
            {
                counts[grade] = 0;
            }

            int completed = 0, passed = 0, gradedCredits = 0;
            double points = 0;

            foreach (Enrollment enrollment in enrollments)
            {
                if (StatusGroup(enrollment) != Completed)
                {
                    continue;
                }

                completed++;
                if (enrollment.IsPassed())
                {
                    passed++;
                }

                string grade = (enrollment.Grade ?? "").Trim().ToUpperInvariant();
                string band = grade.Length == 0 ? "" : grade.Substring(0, 1);
                if (counts.ContainsKey(band))
                {
                    counts[band]++;
                    int credits = Credits(enrollment) > 0 ? Credits(enrollment) : 1;
                    points += GradePoints(grade) * credits;
                    gradedCredits += credits;
                }
            }

            foreach (string grade in Grades)
            {
                string share = completed == 0 ? "-" : Math.Round(100.0 * counts[grade] / completed) + "%";
                table.Rows.Add(grade, counts[grade], share);
            }

            if (completed == 0)
            {
                return "No completed courses yet.";
            }

            string average = gradedCredits == 0 ? "-" : (points / gradedCredits).ToString("0.00");
            return string.Format("{0} completed courses, {1} passed ({2}%). GPA from these grades: {3} (weighted by credit hours).",
                completed, passed, Math.Round(100.0 * passed / completed), average);
        }

        /// <summary>Standard 4-point scale with plus and minus grades.</summary>
        private static double GradePoints(string grade)
        {
            switch (grade)
            {
                case "A+":
                case "A":  return 4.0;
                case "A-": return 3.7;
                case "B+": return 3.3;
                case "B":  return 3.0;
                case "B-": return 2.7;
                case "C+": return 2.3;
                case "C":  return 2.0;
                case "C-": return 1.7;
                case "D+": return 1.3;
                case "D":  return 1.0;
                case "D-": return 0.7;
                default:   return 0.0;
            }
        }
    }
}
