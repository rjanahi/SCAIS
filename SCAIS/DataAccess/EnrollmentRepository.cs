using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class EnrollmentRepository
    {
        public DataTable GetAllEnrollments()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM Enrollments");
        }

        public bool AddEnrollment(int studentId, int offeringId, string grade, string status)
        {
            string query = @"INSERT INTO Enrollments (studentId, offeringId, grade, status) 
                             VALUES (@StudentId, @OfferingId, @Grade, @Status)";
            SqlParameter[] parameters = {
                new SqlParameter("@StudentId", studentId),
                new SqlParameter("@OfferingId", offeringId),
                new SqlParameter("@Grade", grade ?? (object)DBNull.Value),
                new SqlParameter("@Status", status)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteEnrollment(int enrollmentId)
        {
            string query = "DELETE FROM Enrollments WHERE enrollmentId = @Id";
            return DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@Id", enrollmentId) }) > 0;
        }
       
        public DataTable GetEnrollmentsByStudent(int studentId)
        {
            string query = @"SELECT e.enrollmentId, e.studentId, e.offeringId, e.status, e.grade,
                            co.semesterId, co.section,
                            c.courseId, c.courseCode, c.title, c.creditHours
                     FROM Enrollments e
                     INNER JOIN CourseOfferings co ON e.offeringId = co.offeringId
                     INNER JOIN Courses c ON co.courseId = c.courseId
                     WHERE e.studentId = @StudentId";

            SqlParameter[] parameters = {
        new SqlParameter("@StudentId", studentId)
    };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }
    }
}