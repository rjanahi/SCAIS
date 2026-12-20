using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class CourseOfferingRepository
    {
        public DataTable GetAllOfferings()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM CourseOfferings");
        }

        public bool AddOffering(int courseId, int semesterId, string section, int capacity)
        {
            string query = @"INSERT INTO CourseOfferings (courseId, semesterId, section, capacity) 
                             VALUES (@CourseId, @SemesterId, @Section, @Capacity)";
            SqlParameter[] parameters = {
                new SqlParameter("@CourseId", courseId),
                new SqlParameter("@SemesterId", semesterId),
                new SqlParameter("@Section", section),
                new SqlParameter("@Capacity", capacity)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteOffering(int offeringId)
        {
            string query = "DELETE FROM CourseOfferings WHERE offeringId = @Id";
            return DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@Id", offeringId) }) > 0;
        }
      
        public DataTable GetOfferingsBySemester(int semesterId)
        {
            string query = @"SELECT co.offeringId, co.courseId, co.semesterId, co.section, co.capacity,
                            c.courseCode, c.title, c.creditHours
                     FROM CourseOfferings co
                     INNER JOIN Courses c ON co.courseId = c.courseId
                     WHERE co.semesterId = @SemesterId";

            SqlParameter[] parameters = {
        new SqlParameter("@SemesterId", semesterId)
    };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

      
        public bool UpdateOffering(int offeringId, int courseId, int semesterId, string section, int capacity)
        {
            string query = @"UPDATE CourseOfferings 
                     SET courseId = @CourseId, semesterId = @SemesterId, section = @Section, capacity = @Capacity 
                     WHERE offeringId = @OfferingId";

            SqlParameter[] parameters = {
        new SqlParameter("@OfferingId", offeringId),
        new SqlParameter("@CourseId", courseId),
        new SqlParameter("@SemesterId", semesterId),
        new SqlParameter("@Section", section),
        new SqlParameter("@Capacity", capacity)
    };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}