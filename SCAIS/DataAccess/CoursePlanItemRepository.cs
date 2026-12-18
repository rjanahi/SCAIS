using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class CoursePlanItemRepository
    {
        public DataTable GetItemsByPlan(int planId)
        {
            string query = @"SELECT cpi.*, c.courseCode, c.title, c.creditHours 
                             FROM CoursePlanItems cpi
                             INNER JOIN Courses c ON cpi.courseId = c.courseId
                             WHERE cpi.planId = @PlanId";
            return DatabaseHelper.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@PlanId", planId)
            });
        }

        public bool AddPlanItem(int planId, int courseId, int semesterId)
        {
            string query = @"INSERT INTO CoursePlanItems (planId, courseId, semesterId) 
                             VALUES (@PlanId, @CourseId, @SemesterId)";
            SqlParameter[] parameters = {
                new SqlParameter("@PlanId", planId),
                new SqlParameter("@CourseId", courseId),
                new SqlParameter("@SemesterId", semesterId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdatePlanItem(int itemId, int courseId, int semesterId)
        {
            string query = @"UPDATE CoursePlanItems 
                             SET courseId = @CourseId, semesterId = @SemesterId 
                             WHERE itemId = @ItemId";
            SqlParameter[] parameters = {
                new SqlParameter("@ItemId", itemId),
                new SqlParameter("@CourseId", courseId),
                new SqlParameter("@SemesterId", semesterId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool RemovePlanItem(int itemId)
        {
            string query = "DELETE FROM CoursePlanItems WHERE itemId = @ItemId";
            return DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] {
                new SqlParameter("@ItemId", itemId)
            }) > 0;
        }

        public DataTable GetSelectedCourseIdsBySemester(int planId, int semesterId)
        {
            string query = @"SELECT courseId FROM CoursePlanItems 
                             WHERE planId = @PlanId AND semesterId = @SemesterId";
            SqlParameter[] parameters = {
                new SqlParameter("@PlanId", planId),
                new SqlParameter("@SemesterId", semesterId)
            };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }
    }
}