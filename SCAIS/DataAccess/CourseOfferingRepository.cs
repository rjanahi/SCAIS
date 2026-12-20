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
    }
}