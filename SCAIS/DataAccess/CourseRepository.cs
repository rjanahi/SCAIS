using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class CourseRepository
    {
    
        public DataTable GetAllCourses()
        {
            string query = "SELECT * FROM Courses";
            return DatabaseHelper.ExecuteQuery(query);
        }

      
        public bool AddCourse(string courseCode, string title, int creditHours, string description)
        {
            string query = @"INSERT INTO Courses (courseCode, title, creditHours, description) 
                             VALUES (@Code, @Title, @Credits, @Desc)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Code", courseCode),
                new SqlParameter("@Title", title),
                new SqlParameter("@Credits", creditHours),
                new SqlParameter("@Desc", description ?? (object)DBNull.Value)
            };

            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

     
        public bool UpdateCourse(int courseId, string courseCode, string newTitle, int newCredits, string newDesc)
        {
            string query = @"UPDATE Courses 
                             SET courseCode = @Code, title = @Title, creditHours = @Credits, description = @Desc 
                             WHERE courseId = @Id";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", courseId),
                new SqlParameter("@Code", courseCode),
                new SqlParameter("@Title", newTitle),
                new SqlParameter("@Credits", newCredits),
                new SqlParameter("@Desc", newDesc ?? (object)DBNull.Value)
            };

            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

       
        public bool DeleteCourse(int courseId)
        {
            string query = "DELETE FROM Courses WHERE courseId = @Id";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", courseId)
            };

            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }
    }
}