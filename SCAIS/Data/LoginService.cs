using System;
using System.Data;
using System.Data.SqlClient;
using SCAIS.DataAccess;

namespace SCAIS.Data
{
    /// <summary>
    /// Checks a username and password against the Users table and fills in the
    /// logged-in User object. The login screen only calls these two methods, so it
    /// never writes SQL itself (UI layer -> data access layer).
    /// </summary>
    public static class LoginService
    {
        /// <summary>
        /// Returns the user's row (userId, username, fullName, email, role),
        /// or null if the username or password is wrong. The query is parameterised,
        /// so typing SQL into the login box cannot change it.
        /// </summary>
        public static DataRow FindUser(string username, string password)
        {
            const string query = @"SELECT userId, username, fullName, email, role
                                   FROM Users
                                   WHERE username = @Username AND password = @Password";

            DataTable result = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password)
            });

            return result.Rows.Count == 1 ? result.Rows[0] : null;
        }

        /// <summary>
        /// Copies the user's details onto the object the factory created, then adds the
        /// fields that belong only to that role (student number, staff number, ...).
        /// </summary>
        public static void FillUser(User user, DataRow row)
        {
            user.UserId = Convert.ToInt32(row["userId"]);
            user.Username = row["username"].ToString();
            user.FullName = row["fullName"].ToString();
            user.Email = row["email"].ToString();

            SqlParameter[] byUser = { new SqlParameter("@UserId", user.UserId) };

            Student student = user as Student;
            if (student != null)
            {
                DataTable t = DatabaseHelper.ExecuteQuery(
                    "SELECT studentNo, gpa, yearLevel FROM Students WHERE userId = @UserId", byUser);
                if (t.Rows.Count == 1)
                {
                    student.StudentNo = t.Rows[0]["studentNo"].ToString();

                    // GPA is optional when creating a student.
                    if (t.Rows[0]["gpa"] != DBNull.Value)
                    {
                        student.GPA = Convert.ToDouble(t.Rows[0]["gpa"]);
                    }

                    // Year level should be populated for a valid student profile.
                    if (t.Rows[0]["yearLevel"] == DBNull.Value)
                    {
                        throw new InvalidOperationException(
                            "Student profile is incomplete: year level is missing.");
                    }

                    student.YearLevel =
                        Convert.ToInt32(t.Rows[0]["yearLevel"]);
                }
                return;
            }

            Adviser adviser = user as Adviser;
            if (adviser != null)
            {
                DataTable t = DatabaseHelper.ExecuteQuery(
                    "SELECT staffNo, department, officeNo FROM Advisers WHERE userId = @UserId", byUser);
                if (t.Rows.Count == 1)
                {
                    adviser.StaffNo = t.Rows[0]["staffNo"].ToString();
                    adviser.Department = t.Rows[0]["department"].ToString();
                    adviser.OfficeNo = t.Rows[0]["officeNo"].ToString();
                }
                return;
            }

            Administrator admin = user as Administrator;
            if (admin != null)
            {
                DataTable t = DatabaseHelper.ExecuteQuery(
                    "SELECT staffNo FROM Administrators WHERE userId = @UserId", byUser);
                if (t.Rows.Count == 1)
                {
                    admin.StaffNo = t.Rows[0]["staffNo"].ToString();
                }
            }
        }
    }
}
