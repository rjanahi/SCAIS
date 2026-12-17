using System;
using System.Windows.Forms;

namespace SCAIS.Forms
{
    /// <summary>
    /// Picks the dashboard for a logged-in user ("redirect by role" in the use case diagram).
    /// The User object comes from ConcreteUserFactory, so the router only has to look at
    /// which User subclass it received.
    /// </summary>
    internal static class FormRouter
    {
        public static Form CreateDashboard(User user)
        {
            Student student = user as Student;
            if (student != null)
            {
                return new StudentDashboardForm(student);
            }

            Adviser adviser = user as Adviser;
            if (adviser != null)
            {
                return new AdviserDashboardForm(adviser);
            }

            Administrator admin = user as Administrator;
            if (admin != null)
            {
                return new AdminDashboardForm(admin);
            }

            throw new ArgumentException("No dashboard exists for " + user.GetType().Name);
        }
    }
}
