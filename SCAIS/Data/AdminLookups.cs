using System.Data;
using SCAIS.DataAccess;

namespace SCAIS.Data
{
    /// <summary>
    /// Read-only lists for the Administrator screen. They join tables so the grids show
    /// names (course codes, adviser names, semester names) instead of bare ID numbers.
    /// All changes still go through the Administrator class.
    /// </summary>
    public static class AdminLookups
    {
        /// <summary>Accounts without the password column.</summary>
        public static DataTable Users()
        {
            return DatabaseHelper.ExecuteQuery(
                @"SELECT u.userId, u.username, u.fullName, u.email, u.role,
                         COALESCE(s.studentNo, a.staffNo, ad.staffNo) AS idNumber
                  FROM Users u
                  LEFT JOIN Students s ON s.userId = u.userId
                  LEFT JOIN Advisers a ON a.userId = u.userId
                  LEFT JOIN Administrators ad ON ad.userId = u.userId
                  ORDER BY u.role, u.username");
        }

        public static DataTable Courses()
        {
            return DatabaseHelper.ExecuteQuery(
                "SELECT courseId, courseCode, title, creditHours, description FROM Courses ORDER BY courseCode");
        }

        public static DataTable Requisites()
        {
            return DatabaseHelper.ExecuteQuery(
                @"SELECT r.requisiteId, c.courseCode AS course, r.requisiteType AS type,
                         rc.courseCode AS requires, rc.title AS requiresTitle
                  FROM CourseRequisites r
                  INNER JOIN Courses c ON r.courseId = c.courseId
                  INNER JOIN Courses rc ON r.requiredCourseId = rc.courseId
                  ORDER BY c.courseCode, r.requisiteType");
        }

        public static DataTable StudentsWithAdvisers()
        {
            return DatabaseHelper.ExecuteQuery(
                @"SELECT s.studentId, s.studentNo, u.fullName AS student, s.yearLevel, s.gpa,
                         sp.name AS specialization, au.fullName AS adviser
                  FROM Students s
                  INNER JOIN Users u ON s.userId = u.userId
                  LEFT JOIN Specializations sp ON s.specializationId = sp.specializationId
                  LEFT JOIN Advisers a ON s.adviserId = a.adviserId
                  LEFT JOIN Users au ON a.userId = au.userId
                  ORDER BY s.studentNo");
        }

        public static DataTable Advisers()
        {
            return DatabaseHelper.ExecuteQuery(
                @"SELECT a.adviserId, u.fullName + ' (' + a.department + ')' AS name
                  FROM Advisers a INNER JOIN Users u ON a.userId = u.userId
                  ORDER BY u.fullName");
        }

        public static DataTable Offerings()
        {
            return DatabaseHelper.ExecuteQuery(
                @"SELECT co.offeringId, se.name + ' ' + CAST(se.year AS nvarchar(4)) AS semester,
                         c.courseCode, c.title, co.section, co.capacity
                  FROM CourseOfferings co
                  INNER JOIN Courses c ON co.courseId = c.courseId
                  INNER JOIN Semesters se ON co.semesterId = se.semesterId
                  ORDER BY se.startDate DESC, c.courseCode");
        }

        public static DataTable Semesters()
        {
            return DatabaseHelper.ExecuteQuery(
                @"SELECT semesterId, name + ' ' + CAST(year AS nvarchar(4)) AS label
                  FROM Semesters ORDER BY startDate");
        }

        public static DataTable Specializations()
        {
            return DatabaseHelper.ExecuteQuery(
                "SELECT specializationId, name, description FROM Specializations ORDER BY name");
        }
    }
}
