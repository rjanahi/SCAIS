using System;
using System.Windows.Forms;
using SCAIS.DataAccess;

namespace SCAIS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CourseRepository repo = new CourseRepository();
                var dt = repo.GetAllCourses();
                MessageBox.Show("Connection successful! Total courses in database: " + dt.Rows.Count, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
