namespace SCAIS.Forms
{
    /// <summary>
    /// Administrator home screen - PLACEHOLDER.
    /// Fatima (Database &amp; Administrator functionality) fills in each tab:
    /// user accounts, course catalog and requisites, advisee assignment,
    /// semester offerings, specializations and curriculum.
    /// It already inherits the shared header and Log out button from DashboardBaseForm.
    /// </summary>
    public partial class AdminDashboardForm : DashboardBaseForm
    {
        private readonly Administrator admin;

        public AdminDashboardForm(Administrator admin)
        {
            InitializeComponent();
            this.admin = admin;
            ShowSignedInUser("Administrator", admin);
        }
    }
}
