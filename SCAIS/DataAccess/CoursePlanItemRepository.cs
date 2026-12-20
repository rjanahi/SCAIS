using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class CoursePlanItemRepository
    {
        public DataTable GetItemsByPlan(int planId)
        {
            const string query = @"SELECT cpi.planItemId, cpi.planId, cpi.offeringId,
                                          cpi.isRecommended, co.courseId, co.semesterId,
                                          c.courseCode, c.title, c.creditHours
                                   FROM CoursePlanItems cpi
                                   INNER JOIN CourseOfferings co ON cpi.offeringId = co.offeringId
                                   INNER JOIN Courses c ON co.courseId = c.courseId
                                   WHERE cpi.planId = @PlanId";
            return DatabaseHelper.ExecuteQuery(query, new[] {
                new SqlParameter("@PlanId", planId)
            });
        }

        public bool AddPlanItem(int planId, int offeringId, bool isRecommended)
        {
            const string query = @"INSERT INTO CoursePlanItems (planId, offeringId, isRecommended)
                                           VALUES (@PlanId, @OfferingId, @IsRecommended)";
            return DatabaseHelper.ExecuteNonQuery(query, new[] {
                        new SqlParameter("@PlanId", planId),
                        new SqlParameter("@OfferingId", offeringId),
                        new SqlParameter("@IsRecommended", isRecommended)
                    }) == 1;
        }

        public bool UpdatePlanItem(int planItemId, int offeringId, bool isRecommended)
        {
            const string query = @"UPDATE CoursePlanItems
                                           SET offeringId = @OfferingId, isRecommended = @IsRecommended
                                           WHERE planItemId = @PlanItemId";
            return DatabaseHelper.ExecuteNonQuery(query, new[] {
                        new SqlParameter("@PlanItemId", planItemId),
                        new SqlParameter("@OfferingId", offeringId),
                        new SqlParameter("@IsRecommended", isRecommended)
                    }) == 1;
        }

        public bool RemovePlanItem(int planItemId)
        {
            const string query = "DELETE FROM CoursePlanItems WHERE planItemId = @PlanItemId";
            return DatabaseHelper.ExecuteNonQuery(query, new[] {
                        new SqlParameter("@PlanItemId", planItemId)
                    }) == 1;
        }

        public DataTable GetSelectedCourseIdsBySemester(int planId, int semesterId)
        {
            const string query = @"SELECT DISTINCT co.courseId
                                           FROM CoursePlanItems cpi
                                           INNER JOIN CourseOfferings co ON cpi.offeringId = co.offeringId
                                           WHERE cpi.planId = @PlanId
                                             AND co.semesterId = @SemesterId";
            return DatabaseHelper.ExecuteQuery(query, new[] {
                        new SqlParameter("@PlanId", planId),
                        new SqlParameter("@SemesterId", semesterId)
                    });
        }
    }
}