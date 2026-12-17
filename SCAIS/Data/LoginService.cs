using System;

namespace SCAIS.Data
{
    /// <summary>
    /// Checks a username and password and returns the user's role.
    ///
    /// TEMPORARY: this is a stand-in so the login screen and dashboards can be
    /// tested before the database exists. Fatima's data access layer should
    /// replace the body of <see cref="GetRole"/> with a parameterised query
    /// on the Users table. The method signature can stay the same, so
    /// LoginForm does not need to change.
    /// </summary>
    public static class LoginService
    {
        /// <summary>
        /// Returns "Student", "Adviser" or "Administrator" (the role names
        /// ConcreteUserFactory understands), or null if the login is wrong.
        /// </summary>
        public static string GetRole(string username, string password)
        {
            // TODO(Fatima): replace with a database lookup.
            // Demo accounts for UI testing only - remove once the DB is ready.
            if (password != "demo")
            {
                return null;
            }

            switch (username.ToLowerInvariant())
            {
                case "student": return "Student";
                case "adviser": return "Adviser";
                case "admin":   return "Administrator";
                default:        return null;
            }
        }
    }
}
