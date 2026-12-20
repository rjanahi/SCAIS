using System;
using System.Data;
using System.Data.SqlClient;

namespace SCAIS.DataAccess
{
    public class UserRepository
    {
        public DataTable GetAllUsers()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM Users");
        }

        public bool AddUser(string username, string password, string fullName, string email, string role)
        {
            string query = @"INSERT INTO Users (username, password, fullName, email, role) 
                             VALUES (@Username, @Password, @FullName, @Email, @Role)";
            SqlParameter[] parameters = {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email),
                new SqlParameter("@Role", role)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateUser(int userId, string fullName, string email, string role)
        {
            string query = @"UPDATE Users 
                             SET fullName = @FullName, email = @Email, role = @Role 
                             WHERE userId = @Id";
            SqlParameter[] parameters = {
                new SqlParameter("@Id", userId),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email),
                new SqlParameter("@Role", role)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteUser(int userId)
        {
            string query = "DELETE FROM Users WHERE userId = @Id";
            return DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@Id", userId) }) > 0;
        }
    }
}