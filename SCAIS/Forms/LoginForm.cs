using SCAIS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SCAIS.Forms
{
    /// <summary>
    /// The single login screen for all three roles.
    /// Flow: check credentials -> get role -> the factory for that role creates the right
    /// User subclass (Factory Method pattern) -> FormRouter opens that role's dashboard.
    /// When the dashboard closes (log out), this screen comes back.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Factory Method pattern: each role has its own concrete creator.
        /// The login screen only works with the abstract UserFactory and User types,
        /// so adding a new role means adding a new factory, not changing the login logic.
        /// </summary>
        private static UserFactory FactoryFor(string role)
        {
            switch (role)
            {
                case "Student": return new ConcreteStudentFactory();
                case "Adviser": return new ConcreteAdvisorFactory();
                case "Administrator": return new ConcreteAdministratorFactory();
                default: return null;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                lblError.Text = "Enter your username and password.";
                return;
            }

            string role = LoginService.GetRole(username, password);
            if (role == null)
            {
                lblError.Text = "Incorrect username or password.";
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            UserFactory factory = FactoryFor(role);
            User user = factory == null ? null : factory.CreateUser(role);
            if (user == null)
            {
                // The concrete factories must return a new Student / Adviser / Administrator.
                lblError.Text = "The " + role + " account type is not available yet.";
                return;
            }

            user.Username = username;

            Form dashboard = FormRouter.CreateDashboard(user);
            dashboard.FormClosed += Dashboard_FormClosed;

            Hide();
            dashboard.Show();
        }

        /// <summary>Closing a dashboard counts as logging out: show the login screen again.</summary>
        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            txtPassword.Clear();
            lblError.Text = "";
            Show();
            txtUsername.Focus();
        }
    }
}
