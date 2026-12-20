using SCAIS.DataAccess;
using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class CoursePlanRepository
    {
        public DataTable GetPlansByStudent(int studentId)
        {
            const string query = "SELECT * FROM CoursePlans WHERE studentId = @StudentId";
            return DatabaseHelper.ExecuteQuery(query, new[] {
                new SqlParameter("@StudentId", studentId)
            });
        }

        public DataTable GetPlanById(int planId)
        {
            const string query = "SELECT * FROM CoursePlans WHERE planId = @PlanId";
            return DatabaseHelper.ExecuteQuery(query, new[] {
                        new SqlParameter("@PlanId", planId)
                    });
        }

        public bool CreateCoursePlan(int studentId, string status, string adviserRemarks = "")
        {
            const string query = @"INSERT INTO CoursePlans (studentId, status, adviserRemarks)
                                           VALUES (@StudentId, @Status, @Remarks)";
            return DatabaseHelper.ExecuteNonQuery(query, new[] {
                        new SqlParameter("@StudentId", studentId),
                        new SqlParameter("@Status", status),
                        new SqlParameter("@Remarks", adviserRemarks ?? "")
                    }) == 1;
        }

        public bool UpdatePlanStatusAndRemarks(
            int planId, string status, string adviserRemarks, string expectedStatus)
        {
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("A target status is required.", nameof(status));
            if (string.IsNullOrWhiteSpace(expectedStatus))
                throw new ArgumentException("An expected status is required.", nameof(expectedStatus));

            const string query = @"UPDATE CoursePlans
                                           SET status = @Status, adviserRemarks = @Remarks
                                           WHERE planId = @PlanId AND status = @ExpectedStatus";
            return DatabaseHelper.ExecuteNonQuery(query, new[] {
                        new SqlParameter("@PlanId", planId),
                        new SqlParameter("@Status", status),
                        new SqlParameter("@Remarks", (object)adviserRemarks ?? DBNull.Value),
                        new SqlParameter("@ExpectedStatus", expectedStatus)
                    }) == 1;
        }

        public bool UpdatePlanStatusAndRemarks(int planId, string status, string adviserRemarks)
        {
            throw new NotSupportedException(
                "Expected current status is required. Use the four-argument overload.");
        }

        public DataTable GetSubmittedPlansByAdviser(int adviserId)
        {
            const string query = @"SELECT cp.* FROM CoursePlans cp
                                           INNER JOIN Students s ON cp.studentId = s.studentId
                                           WHERE s.adviserId = @AdviserId AND cp.status = 'Submitted'";
            return DatabaseHelper.ExecuteQuery(query, new[] {
                        new SqlParameter("@AdviserId", adviserId)
                    });
        }
    }
}