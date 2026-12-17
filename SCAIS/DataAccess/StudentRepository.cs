using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class StudentRepository
    {
        public DataTable GetAllStudents()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM Students");
        }

        public bool AddStudent(int userId, string studentNo, double gpa, int yearLevel)
        {
            string query = @"INSERT INTO Students (userId, studentNo, gpa, yearLevel) 
                             VALUES (@UserId, @StudentNo, @Gpa, @YearLevel)";
            SqlParameter[] parameters = {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@StudentNo", studentNo),
                new SqlParameter("@Gpa", gpa),
                new SqlParameter("@YearLevel", yearLevel)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool AssignAdviser(int studentId, int adviserId)
        {
            string query = "UPDATE Students SET adviserId = @AdviserId WHERE studentId = @StudentId";
            SqlParameter[] parameters = {
                new SqlParameter("@AdviserId", adviserId),
                new SqlParameter("@StudentId", studentId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteStudent(int studentId)
        {
            string query = "DELETE FROM Students WHERE studentId = @Id";
            return DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@Id", studentId) }) > 0;
        }
    }
}
}
