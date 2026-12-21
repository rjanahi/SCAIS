using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SCAIS.Data;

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

            DataRow account;
            try
            {
                account = LoginService.FindUser(username, password);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not connect to the database.\n\n" + ex.Message, "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (account == null)
            {
                lblError.Text = "Incorrect username or password.";
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            string role = account["role"].ToString();
            UserFactory factory = FactoryFor(role);
            User user = factory == null ? null : factory.CreateUser(role);
            if (user == null)
            {
                lblError.Text = "The " + role + " account type is not supported.";
                return;
            }

            Form dashboard;
            try
            {
                LoginService.FillUser(user, account);
                dashboard = FormRouter.CreateDashboard(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open your dashboard.\n\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
