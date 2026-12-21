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

        /// <summary>Creates a student: a Users row, then a Students row that uses the new userId.</summary>
        public bool AddStudentUser(string username, string password, string fullName, string email,
            string studentNo, double? gpa, int yearLevel, int specializationId, int adviserId)
        {
            return AddUserWithRole(username, password, fullName, email, "Student",
                @"INSERT INTO Students (userId, studentNo, gpa, yearLevel, specializationId, adviserId)
                  VALUES (@UserId, @StudentNo, @Gpa, @YearLevel, @SpecId, @AdviserId)",
                new SqlParameter("@StudentNo", studentNo),
                new SqlParameter("@Gpa", (object)gpa ?? DBNull.Value),
                new SqlParameter("@YearLevel", yearLevel),
                new SqlParameter("@SpecId", specializationId),
                new SqlParameter("@AdviserId", adviserId));
        }

        /// <summary>Creates an adviser: a Users row, then an Advisers row that uses the new userId.</summary>
        public bool AddAdviserUser(string username, string password, string fullName, string email,
            string staffNo, string department, string officeNo)
        {
            return AddUserWithRole(username, password, fullName, email, "Adviser",
                @"INSERT INTO Advisers (userId, staffNo, department, officeNo)
                  VALUES (@UserId, @StaffNo, @Department, @OfficeNo)",
                new SqlParameter("@StaffNo", staffNo),
                new SqlParameter("@Department", department),
                new SqlParameter("@OfficeNo", officeNo));
        }

        /// <summary>Creates an administrator: a Users row, then an Administrators row that uses the new userId.</summary>
        public bool AddAdministratorUser(string username, string password, string fullName, string email,
            string staffNo)
        {
            return AddUserWithRole(username, password, fullName, email, "Administrator",
                "INSERT INTO Administrators (userId, staffNo) VALUES (@UserId, @StaffNo)",
                new SqlParameter("@StaffNo", staffNo));
        }

        /// <summary>
        /// Inserts the Users row first to get its userId, then the role row with that userId.
        /// Both run in one transaction, so a failure leaves no half-created account behind.
        /// </summary>
        private bool AddUserWithRole(string username, string password, string fullName, string email, string role,
            string roleInsert, params SqlParameter[] roleParameters)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int userId;
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO Users (username, password, fullName, email, role)
                              OUTPUT INSERTED.userId
                              VALUES (@Username, @Password, @FullName, @Email, @Role)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.Parameters.AddWithValue("@Password", password);
                            cmd.Parameters.AddWithValue("@FullName", fullName);
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.Parameters.AddWithValue("@Role", role);
                            userId = (int)cmd.ExecuteScalar();
                        }

                        using (SqlCommand cmd = new SqlCommand(roleInsert, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            cmd.Parameters.AddRange(roleParameters);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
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
            // The role row and notifications point at the Users row, so they go first.
            // A student with enrollments or plans, or an adviser with advisees, is refused
            // by the database (error 547) and nothing is deleted.
            string query = @"BEGIN TRANSACTION;
                             DELETE FROM Notifications WHERE userId = @Id;
                             DELETE FROM Students WHERE userId = @Id;
                             DELETE FROM Advisers WHERE userId = @Id;
                             DELETE FROM Administrators WHERE userId = @Id;
                             DELETE FROM Users WHERE userId = @Id;
                             COMMIT;";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SET XACT_ABORT ON; " + query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", userId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}