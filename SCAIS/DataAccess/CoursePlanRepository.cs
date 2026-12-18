using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class CoursePlanRepository
    {
        public DataTable GetPlansByStudent(int studentId)
        {
            string query = "SELECT * FROM CoursePlans WHERE studentId = @StudentId";
            return DatabaseHelper.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@StudentId", studentId)
            });
        }

        public DataTable GetPlanById(int planId)
        {
            string query = "SELECT * FROM CoursePlans WHERE planId = @PlanId";
            return DatabaseHelper.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@PlanId", planId)
            });
        }

        public bool CreateCoursePlan(int studentId, string status, string adviserRemarks = "")
        {
            string query = @"INSERT INTO CoursePlans (studentId, status, adviserRemarks) 
                             VALUES (@StudentId, @Status, @Remarks)";
            SqlParameter[] parameters = {
                new SqlParameter("@StudentId", studentId),
                new SqlParameter("@Status", status),
                new SqlParameter("@Remarks", adviserRemarks ?? "")
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdatePlanStatusAndRemarks(int planId, string status, string adviserRemarks)
        {
            string query = @"UPDATE CoursePlans 
                             SET status = @Status, adviserRemarks = @Remarks 
                             WHERE planId = @PlanId";
            SqlParameter[] parameters = {
                new SqlParameter("@PlanId", planId),
                new SqlParameter("@Status", status),
                new SqlParameter("@Remarks", adviserRemarks ?? "")
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public DataTable GetSubmittedPlansByAdviser(int adviserId)
        {
            string query = @"SELECT cp.* FROM CoursePlans cp
                             INNER JOIN Students s ON cp.studentId = s.studentId
                             WHERE s.adviserId = @AdviserId AND cp.status = 'Submitted'";
            return DatabaseHelper.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@AdviserId", adviserId)
            });
        }
    }
}