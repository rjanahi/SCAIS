using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class SemesterRepository
    {
        public DataTable GetAllSemesters()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM Semesters");
        }

        public bool AddSemester(string name, int year, DateTime startDate)
        {
            string query = @"INSERT INTO Semesters (name, year, startDate) 
                             VALUES (@Name, @Year, @StartDate)";
            SqlParameter[] parameters = {
                new SqlParameter("@Name", name),
                new SqlParameter("@Year", year),
                new SqlParameter("@StartDate", startDate)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteSemester(int semesterId)
        {
            string query = "DELETE FROM Semesters WHERE semesterId = @Id";
            return DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@Id", semesterId) }) > 0;
        }
    }
}
