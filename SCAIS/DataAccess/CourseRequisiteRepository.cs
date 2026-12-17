using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class CourseRequisiteRepository
    {
        public DataTable GetAllRequisites()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM CourseRequisites");
        }

        public bool AddRequisite(int courseId, int requiredCourseId, string requisiteType)
        {
            string query = @"INSERT INTO CourseRequisites (courseId, requiredCourseId, requisiteType) 
                             VALUES (@CourseId, @RequiredId, @Type)";
            SqlParameter[] parameters = {
                new SqlParameter("@CourseId", courseId),
                new SqlParameter("@RequiredId", requiredCourseId),
                new SqlParameter("@Type", requisiteType)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteRequisite(int requisiteId)
        {
            string query = "DELETE FROM CourseRequisites WHERE requisiteId = @Id";
            return DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@Id", requisiteId) }) > 0;
        }
    }
}