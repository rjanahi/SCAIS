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
        public DataTable GetRequisitesByCourse(int courseId)
        {
            string query = @"SELECT cr.requisiteId, cr.courseId, cr.requiredCourseId, cr.requisiteType,
                            c.courseCode, c.title, c.creditHours
                     FROM CourseRequisites cr
                     INNER JOIN Courses c ON cr.requiredCourseId = c.courseId
                     WHERE cr.courseId = @CourseId";

            SqlParameter[] parameters = {
        new SqlParameter("@CourseId", courseId)
    };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

       
        public bool UpdateRequisite(int requisiteId, int requiredCourseId, string requisiteType)
        {
            string query = @"UPDATE CourseRequisites 
                     SET requiredCourseId = @RequiredCourseId, requisiteType = @RequisiteType 
                     WHERE requisiteId = @RequisiteId";

            SqlParameter[] parameters = {
        new SqlParameter("@RequisiteId", requisiteId),
        new SqlParameter("@RequiredCourseId", requiredCourseId),
        new SqlParameter("@RequisiteType", requisiteType)
    };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}