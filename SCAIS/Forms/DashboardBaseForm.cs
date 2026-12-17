using System;
using System.Windows.Forms;

namespace SCAIS.Forms
{
    /// <summary>
    /// Base window for every dashboard (Student, Adviser, Administrator).
    /// It owns the shared header bar (title, signed-in user, Log out button) and an
    /// empty <c>contentPanel</c> that each dashboard fills with its own controls.
    /// Inheriting from this keeps all dashboards consistent and avoids repeating the header.
    /// </summary>
    public partial class DashboardBaseForm : Form
    {
        // Parameterless constructor is required by the Visual Studio designer.
        public DashboardBaseForm()
        {
            InitializeComponent();
        }

        /// <summary>Sets the header and window title for the signed-in role.</summary>
        protected void ShowSignedInUser(string roleTitle, User user)
        {
            lblTitle.Text = "SCAIS - " + roleTitle + " Dashboard";
            Text = lblTitle.Text;

            // Show the full name when it is known (from the database), otherwise the username.
            string name = string.IsNullOrEmpty(user.FullName) ? user.Username : user.FullName;
            lblUser.Text = string.IsNullOrEmpty(name)
                ? "Signed in as " + roleTitle
                : "Signed in as " + name + " (" + roleTitle + ")";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Log out of SCAIS?", "Log out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                // LoginForm listens for FormClosed and shows itself again.
                Close();
            }
        }
    }
}
