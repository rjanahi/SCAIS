using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SCAIS.Data;

namespace SCAIS.Forms
{
    /// <summary>
    /// Administrator home screen. Each tab shows a list and a row of inputs underneath:
    ///  - User Accounts: add, update, delete accounts
    ///  - Course Catalog: add, update, delete courses and define prerequisites / corequisites
    ///  - Assign Advisees: link a student to an adviser
    ///  - Semester Offerings: offer a course in a semester (section, capacity)
    ///  - Specializations: add, update, delete specializations
    /// Every change is made through the Administrator class (Fatima's admin logic);
    /// the form only collects the input and shows the result.
    /// The controls are created in code because all five tabs share the same layout.
    /// </summary>
    public partial class AdminDashboardForm : DashboardBaseForm
    {
        private readonly Administrator admin;

        private DataGridView gridUsers, gridCourses, gridRequisites, gridStudents, gridOfferings, gridSpecs;
        private TextBox txtUserName, txtUserPassword, txtUserFullName, txtUserEmail;
        private ComboBox cboUserRole;
        // Extra fields for each role. Only the row for the chosen role is shown.
        private FlowLayoutPanel studentFields, adviserFields, adminFields;
        private TextBox txtStudentNo, txtStudentGpa, txtAdviserStaffNo, txtAdviserDept, txtAdviserOffice, txtAdminStaffNo;
        private ComboBox cboStudentYear, cboStudentSpec, cboStudentAdviser;
        private TextBox txtCourseCode, txtCourseTitle, txtCourseCredits, txtCourseDesc;
        private ComboBox cboReqCourse, cboReqRequired, cboReqType;
        private ComboBox cboAdviser;
        private ComboBox cboOfferCourse, cboOfferSemester;
        private TextBox txtOfferSection, txtOfferCapacity;
        private TextBox txtSpecName, txtSpecDesc;

        public AdminDashboardForm(Administrator admin)
        {
            InitializeComponent();
            this.admin = admin;
            ShowSignedInUser("Administrator", admin);

            BuildUsersTab();
            BuildCoursesTab();
            BuildAssignTab();
            BuildOfferingsTab();
            BuildSpecializationsTab();
            tabSpecializations.Text = "Specializations";

            UiStyle.Run(this, ReloadAll);
        }

        private void ReloadAll()
        {
            gridUsers.DataSource = AdminLookups.Users();
            gridCourses.DataSource = AdminLookups.Courses();
            gridRequisites.DataSource = AdminLookups.Requisites();
            gridStudents.DataSource = AdminLookups.StudentsWithAdvisers();
            gridOfferings.DataSource = AdminLookups.Offerings();
            gridSpecs.DataSource = AdminLookups.Specializations();

            FillCombo(cboReqCourse, AdminLookups.Courses(), "courseCode", "courseId");
            FillCombo(cboReqRequired, AdminLookups.Courses(), "courseCode", "courseId");
            FillCombo(cboOfferCourse, AdminLookups.Courses(), "courseCode", "courseId");
            FillCombo(cboOfferSemester, AdminLookups.Semesters(), "label", "semesterId");
            FillCombo(cboAdviser, AdminLookups.Advisers(), "name", "adviserId");
            FillCombo(cboStudentAdviser, AdminLookups.Advisers(), "name", "adviserId");
            FillCombo(cboStudentSpec, AdminLookups.Specializations(), "name", "specializationId");
        }

        // ------------------------------------------------------------------
        // User Accounts
        // ------------------------------------------------------------------

        private void BuildUsersTab()
        {
            FlowLayoutPanel inputs;
            gridUsers = AddGridArea(tabUsers, out inputs);
            txtUserName = AddText(inputs, "Username", 110);
            txtUserPassword = AddText(inputs, "Password (new accounts)", 140);
            txtUserFullName = AddText(inputs, "Full name", 150);
            txtUserEmail = AddText(inputs, "Email", 150);
            cboUserRole = AddCombo(inputs, "Role", 110);
            cboUserRole.Items.AddRange(new object[] { "Student", "Adviser", "Administrator" });

            // A second strip, under the first, with the fields the chosen role needs and the buttons.
            FlowLayoutPanel roleStrip = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                Padding = new Padding(4, 4, 4, 0),
                WrapContents = false,
                AutoScroll = true
            };
            tabUsers.Controls.Add(roleStrip); // added last, so it docks below the first strip

            studentFields = AddRoleGroup(roleStrip);
            txtStudentNo = AddText(studentFields, "Student no.", 80);
            txtStudentGpa = AddText(studentFields, "GPA (optional)", 70);
            cboStudentYear = AddCombo(studentFields, "Year level", 55);
            cboStudentYear.Items.AddRange(new object[] { 1, 2, 3, 4 });
            cboStudentSpec = AddCombo(studentFields, "Specialization", 140);
            cboStudentAdviser = AddCombo(studentFields, "Adviser", 180);

            adviserFields = AddRoleGroup(roleStrip);
            txtAdviserStaffNo = AddText(adviserFields, "Staff no.", 90);
            txtAdviserDept = AddText(adviserFields, "Department", 170);
            txtAdviserOffice = AddText(adviserFields, "Office no.", 90);

            adminFields = AddRoleGroup(roleStrip);
            txtAdminStaffNo = AddText(adminFields, "Staff no.", 90);

            AddButton(roleStrip, "Add", AddUser_Click);
            AddButton(roleStrip, "Update selected", UpdateUser_Click);
            AddButton(roleStrip, "Delete selected", DeleteUser_Click);

            cboUserRole.SelectedIndexChanged += (s, e) => ShowRoleFields();
            ShowRoleFields();

            gridUsers.SelectionChanged += (s, e) =>
            {
                DataRow row = Selected(gridUsers);
                if (row == null) return;
                txtUserName.Text = row["username"].ToString();
                txtUserFullName.Text = row["fullName"].ToString();
                txtUserEmail.Text = row["email"].ToString();
                cboUserRole.Text = row["role"].ToString();
                txtUserPassword.Clear();
            };
        }

        private static FlowLayoutPanel AddRoleGroup(FlowLayoutPanel strip)
        {
            FlowLayoutPanel group = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0)
            };
            strip.Controls.Add(group);
            return group;
        }

        /// <summary>Shows only the extra fields of the role chosen in the Role list.</summary>
        private void ShowRoleFields()
        {
            studentFields.Visible = cboUserRole.Text == "Student";
            adviserFields.Visible = cboUserRole.Text == "Adviser";
            adminFields.Visible = cboUserRole.Text == "Administrator";
        }

        private void AddUser_Click(object sender, EventArgs e)
        {
            if (!Required(txtUserName, txtUserPassword, txtUserFullName, txtUserEmail) || !RequiredCombo(cboUserRole))
                return;
            if (!txtUserEmail.Text.Contains("@"))
            {
                Warn("Enter a valid email address.");
                return;
            }

            string username = txtUserName.Text.Trim(), password = txtUserPassword.Text;
            string fullName = txtUserFullName.Text.Trim(), email = txtUserEmail.Text.Trim();

            switch (cboUserRole.Text)
            {
                case "Student":
                    if (!Required(txtStudentNo) || !RequiredCombo(cboStudentYear) ||
                        !RequiredCombo(cboStudentSpec) || !RequiredCombo(cboStudentAdviser))
                        return;
                    double? gpa = null;
                    if (txtStudentGpa.Text.Trim().Length > 0)
                    {
                        double value;
                        if (!double.TryParse(txtStudentGpa.Text.Trim(), out value) || value < 0 || value > 4)
                        {
                            Warn("GPA must be a number from 0 to 4, or left empty.");
                            txtStudentGpa.Focus();
                            return;
                        }
                        gpa = value;
                    }
                    int year = (int)cboStudentYear.SelectedItem;
                    int specId = (int)cboStudentSpec.SelectedValue;
                    int adviserId = (int)cboStudentAdviser.SelectedValue;
                    Save(() => admin.AddStudentAccount(username, password, fullName, email,
                        txtStudentNo.Text.Trim(), gpa, year, specId, adviserId), "Student account added.");
                    break;

                case "Adviser":
                    if (!Required(txtAdviserStaffNo, txtAdviserDept, txtAdviserOffice))
                        return;
                    Save(() => admin.AddAdviserAccount(username, password, fullName, email,
                        txtAdviserStaffNo.Text.Trim(), txtAdviserDept.Text.Trim(), txtAdviserOffice.Text.Trim()),
                        "Adviser account added.");
                    break;

                default:
                    if (!Required(txtAdminStaffNo))
                        return;
                    Save(() => admin.AddAdministratorAccount(username, password, fullName, email,
                        txtAdminStaffNo.Text.Trim()), "Administrator account added.");
                    break;
            }
        }

        private void UpdateUser_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedOrWarn(gridUsers);
            if (row == null || !Required(txtUserFullName, txtUserEmail) || !RequiredCombo(cboUserRole))
                return;
            if (cboUserRole.Text != row["role"].ToString())
            {
                Warn("The role of an existing account cannot be changed, because each role has its own record. " +
                     "Delete the account and add it again with the new role.");
                return;
            }

            Save(() => admin.UpdateUserAccount(Convert.ToInt32(row["userId"]), txtUserFullName.Text.Trim(),
                txtUserEmail.Text.Trim(), cboUserRole.Text), "Account updated.");
        }

        private void DeleteUser_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedOrWarn(gridUsers);
            if (row == null || !Confirm("Delete the account " + row["username"] + "?"))
                return;

            Save(() => admin.DeleteUserAccount(Convert.ToInt32(row["userId"])), "Account deleted.");
        }

        // ------------------------------------------------------------------
        // Course Catalog and requisites
        // ------------------------------------------------------------------

        private void BuildCoursesTab()
        {
            SplitContainer split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal
            };
            tabCourses.Controls.Add(split);
            split.SplitterDistance = 270; // set after docking, once the panel has its real height

            FlowLayoutPanel inputs;
            gridCourses = AddGridArea(split.Panel1, out inputs);
            txtCourseCode = AddText(inputs, "Code", 80);
            txtCourseTitle = AddText(inputs, "Title", 190);
            txtCourseCredits = AddText(inputs, "Credits", 55);
            txtCourseDesc = AddText(inputs, "Description", 190);
            AddButton(inputs, "Add", AddCourse_Click);
            AddButton(inputs, "Update selected", UpdateCourse_Click);
            AddButton(inputs, "Delete selected", DeleteCourse_Click);

            gridCourses.SelectionChanged += (s, e) =>
            {
                DataRow row = Selected(gridCourses);
                if (row == null) return;
                txtCourseCode.Text = row["courseCode"].ToString();
                txtCourseTitle.Text = row["title"].ToString();
                txtCourseCredits.Text = row["creditHours"].ToString();
                txtCourseDesc.Text = row["description"].ToString();
            };

            FlowLayoutPanel reqInputs;
            gridRequisites = AddGridArea(split.Panel2, out reqInputs);
            cboReqCourse = AddCombo(reqInputs, "Course", 100);
            cboReqType = AddCombo(reqInputs, "Type", 110);
            cboReqType.Items.AddRange(new object[] { "Prerequisite", "Corequisite" });
            cboReqRequired = AddCombo(reqInputs, "Requires", 100);
            AddButton(reqInputs, "Add requisite", AddRequisite_Click);
        }

        private bool ReadCredits(out int credits)
        {
            if (!int.TryParse(txtCourseCredits.Text.Trim(), out credits) || credits < 1 || credits > 12)
            {
                Warn("Credits must be a whole number from 1 to 12.");
                txtCourseCredits.Focus();
                return false;
            }
            return true;
        }

        private void AddCourse_Click(object sender, EventArgs e)
        {
            int credits;
            if (!Required(txtCourseCode, txtCourseTitle) || !ReadCredits(out credits))
                return;

            Save(() => admin.AddCourse(txtCourseCode.Text.Trim(), txtCourseTitle.Text.Trim(), credits,
                txtCourseDesc.Text.Trim()), "Course added.");
        }

        private void UpdateCourse_Click(object sender, EventArgs e)
        {
            int credits;
            DataRow row = SelectedOrWarn(gridCourses);
            if (row == null || !Required(txtCourseCode, txtCourseTitle) || !ReadCredits(out credits))
                return;

            Save(() => admin.UpdateCourse(Convert.ToInt32(row["courseId"]), txtCourseCode.Text.Trim(),
                txtCourseTitle.Text.Trim(), credits, txtCourseDesc.Text.Trim()), "Course updated.");
        }

        private void DeleteCourse_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedOrWarn(gridCourses);
            if (row == null || !Confirm("Delete the course " + row["courseCode"] + "?"))
                return;

            Save(() => admin.DeleteCourse(Convert.ToInt32(row["courseId"])), "Course deleted.");
        }

        private void AddRequisite_Click(object sender, EventArgs e)
        {
            if (!RequiredCombo(cboReqCourse) || !RequiredCombo(cboReqType) || !RequiredCombo(cboReqRequired))
                return;

            int courseId = (int)cboReqCourse.SelectedValue;
            int requiredId = (int)cboReqRequired.SelectedValue;
            if (courseId == requiredId)
            {
                Warn("A course cannot be a requisite of itself.");
                return;
            }

            Save(() => admin.AddRequisite(courseId, requiredId, cboReqType.Text), "Requisite added.");
        }

        // ------------------------------------------------------------------
        // Assign Advisees
        // ------------------------------------------------------------------

        private void BuildAssignTab()
        {
            FlowLayoutPanel inputs;
            gridStudents = AddGridArea(tabAssign, out inputs);
            cboAdviser = AddCombo(inputs, "Adviser for the selected student", 260);
            AddButton(inputs, "Assign", Assign_Click);
        }

        private void Assign_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedOrWarn(gridStudents);
            if (row == null || !RequiredCombo(cboAdviser))
                return;

            int adviserId = (int)cboAdviser.SelectedValue;
            Save(() => admin.AssignAdviseeById(Convert.ToInt32(row["studentId"]), adviserId),
                row["student"] + " is now assigned to " + cboAdviser.Text + ".");
        }

        // ------------------------------------------------------------------
        // Semester Offerings
        // ------------------------------------------------------------------

        private void BuildOfferingsTab()
        {
            FlowLayoutPanel inputs;
            gridOfferings = AddGridArea(tabOfferings, out inputs);
            cboOfferSemester = AddCombo(inputs, "Semester", 140);
            cboOfferCourse = AddCombo(inputs, "Course", 100);
            txtOfferSection = AddText(inputs, "Section", 60);
            txtOfferCapacity = AddText(inputs, "Capacity", 60);
            AddButton(inputs, "Add offering", AddOffering_Click);
        }

        private void AddOffering_Click(object sender, EventArgs e)
        {
            int capacity;
            if (!RequiredCombo(cboOfferSemester) || !RequiredCombo(cboOfferCourse) || !Required(txtOfferSection))
                return;
            if (!int.TryParse(txtOfferCapacity.Text.Trim(), out capacity) || capacity < 1)
            {
                Warn("Capacity must be a whole number greater than 0.");
                return;
            }

            int courseId = (int)cboOfferCourse.SelectedValue;
            int semesterId = (int)cboOfferSemester.SelectedValue;
            Save(() => admin.AddCourseOffering(courseId, semesterId, txtOfferSection.Text.Trim(), capacity),
                "Offering added.");
        }

        // ------------------------------------------------------------------
        // Specializations
        // ------------------------------------------------------------------

        private void BuildSpecializationsTab()
        {
            FlowLayoutPanel inputs;
            gridSpecs = AddGridArea(tabSpecializations, out inputs);
            txtSpecName = AddText(inputs, "Name", 170);
            txtSpecDesc = AddText(inputs, "Description", 300);
            AddButton(inputs, "Add", AddSpec_Click);
            AddButton(inputs, "Update selected", UpdateSpec_Click);
            AddButton(inputs, "Delete selected", DeleteSpec_Click);

            gridSpecs.SelectionChanged += (s, e) =>
            {
                DataRow row = Selected(gridSpecs);
                if (row == null) return;
                txtSpecName.Text = row["name"].ToString();
                txtSpecDesc.Text = row["description"].ToString();
            };
        }

        private void AddSpec_Click(object sender, EventArgs e)
        {
            if (!Required(txtSpecName))
                return;
            Save(() => admin.AddSpecialization(txtSpecName.Text.Trim(), txtSpecDesc.Text.Trim()),
                "Specialization added.");
        }

        private void UpdateSpec_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedOrWarn(gridSpecs);
            if (row == null || !Required(txtSpecName))
                return;
            Save(() => admin.UpdateSpecialization(Convert.ToInt32(row["specializationId"]),
                txtSpecName.Text.Trim(), txtSpecDesc.Text.Trim()), "Specialization updated.");
        }

        private void DeleteSpec_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedOrWarn(gridSpecs);
            if (row == null || !Confirm("Delete the specialization " + row["name"] + "?"))
                return;
            Save(() => admin.DeleteSpecialization(Convert.ToInt32(row["specializationId"])),
                "Specialization deleted.");
        }

        // ------------------------------------------------------------------
        // Shared helpers
        // ------------------------------------------------------------------

        /// <summary>
        /// Runs an Administrator change, then reloads the lists. A database refusal
        /// (for example deleting a course that students are enrolled in) is shown as a
        /// friendly message instead of crashing.
        /// </summary>
        private void Save(Func<bool> change, string successMessage)
        {
            bool ok = false;
            try
            {
                ok = change();
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                string reason = ex.Number == 547
                    ? "Other records still use this item (for example enrollments or plans), so it cannot be changed or deleted."
                    : ex.Number == 2627 || ex.Number == 2601
                        ? "That value already exists."
                        : ex.Message;
                Warn(reason);
                return;
            }

            if (!ok)
            {
                Warn("Nothing was changed.");
                return;
            }

            UiStyle.Run(this, ReloadAll);
            MessageBox.Show(this, successMessage, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Adds a list that fills the area and an input strip along the bottom.</summary>
        private static DataGridView AddGridArea(Control parent, out FlowLayoutPanel inputs)
        {
            DataGridView grid = new DataGridView { Dock = DockStyle.Fill };
            UiStyle.SetupGrid(grid);
            grid.AutoGenerateColumns = true;
            grid.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn column in grid.Columns)
                    column.HeaderText = Heading(column.DataPropertyName);
            };

            inputs = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                Padding = new Padding(4, 6, 4, 4),
                WrapContents = false,
                AutoScroll = true
            };

            parent.Controls.Add(grid);
            parent.Controls.Add(inputs);
            return grid;
        }

        /// <summary>Turns a column name such as "creditHours" into "Credit Hours" for the grid header.</summary>
        private static string Heading(string name)
        {
            System.Text.StringBuilder text = new System.Text.StringBuilder();
            foreach (char c in name)
            {
                if (char.IsUpper(c) && text.Length > 0) text.Append(' ');
                text.Append(text.Length == 0 ? char.ToUpper(c) : c);
            }
            string heading = text.ToString().Replace(" Id", " ID").Replace("Gpa", "GPA");
            return heading.StartsWith("Id ") ? "ID" + heading.Substring(2) : heading;
        }

        private static TextBox AddText(FlowLayoutPanel panel, string caption, int width)
        {
            TextBox box = new TextBox { Width = width };
            panel.Controls.Add(Labelled(caption, box));
            return box;
        }

        private static ComboBox AddCombo(FlowLayoutPanel panel, string caption, int width)
        {
            ComboBox box = new ComboBox { Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            panel.Controls.Add(Labelled(caption, box));
            return box;
        }

        private static Control Labelled(string caption, Control input)
        {
            Panel holder = new Panel { Width = input.Width + 6, Height = 46, Margin = new Padding(0, 0, 6, 0) };
            Label label = new Label { Text = caption, AutoSize = true, Location = new Point(0, 0) };
            input.Location = new Point(0, 18);
            holder.Controls.Add(label);
            holder.Controls.Add(input);
            if (label.PreferredWidth > input.Width) holder.Width = label.PreferredWidth + 6;
            return holder;
        }

        private static void AddButton(FlowLayoutPanel panel, string text, EventHandler click)
        {
            Button button = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 27,
                Margin = new Padding(4, 17, 0, 0),
                BackColor = UiStyle.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.Click += click;
            panel.Controls.Add(button);
        }

        private static void FillCombo(ComboBox box, DataTable data, string display, string value)
        {
            box.DisplayMember = display;
            box.ValueMember = value;
            box.DataSource = data;
            box.SelectedIndex = -1;
        }

        private static DataRow Selected(DataGridView grid)
        {
            DataRowView view = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
            return view == null ? null : view.Row;
        }

        private DataRow SelectedOrWarn(DataGridView grid)
        {
            DataRow row = Selected(grid);
            if (row == null) Warn("Select a row in the list first.");
            return row;
        }

        private bool Required(params TextBox[] boxes)
        {
            foreach (TextBox box in boxes)
            {
                if (box.Text.Trim().Length == 0)
                {
                    Warn("Fill in every field before saving.");
                    box.Focus();
                    return false;
                }
            }
            return true;
        }

        private bool RequiredCombo(ComboBox box)
        {
            if (box.SelectedIndex < 0)
            {
                Warn("Choose a value from every list before saving.");
                box.Focus();
                return false;
            }
            return true;
        }

        private bool Confirm(string question)
        {
            return MessageBox.Show(this, question, "Confirm", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
