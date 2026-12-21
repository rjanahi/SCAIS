using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class StudentRepository
    {
        public DataTable GetAllStudents()
        {
            return DatabaseHelper.ExecuteQuery(
                @"SELECT s.*, u.fullName, u.email, u.username
                  FROM Students s INNER JOIN Users u ON s.userId = u.userId");
        }

        public DataTable GetStudentById(int studentId)
        {
            string query = "SELECT * FROM Students WHERE studentId = @StudentId";
            return DatabaseHelper.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@StudentId", studentId)
            });
        }

       
        public DataTable GetStudentByUserId(int userId)
        {
            string query = "SELECT * FROM Students WHERE userId = @UserId";
            return DatabaseHelper.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@UserId", userId)
            });
        }

       
        public DataTable GetStudentsByAdviser(int adviserId)
        {
            string query = "SELECT * FROM Students WHERE adviserId = @AdviserId";
            return DatabaseHelper.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@AdviserId", adviserId)
            });
        }

        
        public bool AddStudent(int userId, string studentNo, double gpa, int yearLevel, int? specializationId)
        {
            string query = @"INSERT INTO Students (userId, studentNo, gpa, yearLevel, specializationId) 
                             VALUES (@UserId, @StudentNo, @Gpa, @YearLevel, @SpecId)";
            SqlParameter[] parameters = {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@StudentNo", studentNo),
                new SqlParameter("@Gpa", gpa),
                new SqlParameter("@YearLevel", yearLevel),
                new SqlParameter("@SpecId", (object)specializationId ?? DBNull.Value)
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

       
        public bool UpdateStudentSpecialization(int studentId, int specializationId)
        {
            string query = "UPDATE Students SET specializationId = @SpecId WHERE studentId = @StudentId";
            SqlParameter[] parameters = {
                new SqlParameter("@SpecId", specializationId),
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

