using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS.Forms
{
    /// <summary>
    /// Shared look for every screen, so all grids and colours are consistent
    /// across the Student, Adviser and Administrator dashboards.
    /// </summary>
    internal static class UiStyle
    {
        /// <summary>Main brand colour (header bar, primary buttons).</summary>
        public static readonly Color Primary = Color.FromArgb(31, 56, 100);

        /// <summary>Light row tint used on alternating grid rows.</summary>
        public static readonly Color RowTint = Color.FromArgb(242, 245, 250);

        /// <summary>
        /// Makes a grid read-only, full-row select and fills its width,
        /// then creates one text column per header.
        /// Column names are "col" + the header without spaces, e.g. "colCourseCode".
        /// </summary>
        public static void SetupGrid(DataGridView grid, params string[] headers)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AlternatingRowsDefaultCellStyle.BackColor = RowTint;

            grid.Columns.Clear();
            foreach (string header in headers)
            {
                grid.Columns.Add(ColumnName(header), header);
            }
        }

        /// <summary>
        /// Adds a tick-box column called "colSelect" as the first column.
        /// Only that column stays editable; all the others remain read-only.
        /// </summary>
        public static void AddSelectColumn(DataGridView grid)
        {
            DataGridViewCheckBoxColumn select = new DataGridViewCheckBoxColumn();
            select.Name = "colSelect";
            select.HeaderText = "Select";
            select.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            select.Width = 60;
            grid.Columns.Insert(0, select);

            grid.ReadOnly = false;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.ReadOnly = column != select;
            }
        }

        /// <summary>
        /// The domain methods return null while they are still stubs (or when there is no data).
        /// Screens loop over OrEmpty(list) so a null list shows as an empty grid instead of crashing.
        /// </summary>
        public static List<T> OrEmpty<T>(List<T> list)
        {
            return list ?? new List<T>();
        }

        /// <summary>
        /// Runs a domain call and shows any problem in a message box instead of crashing.
        /// Business rules throw InvalidOperationException / ArgumentException with a message
        /// meant for the user (for example "Missing prerequisite: Programming 1"), so that
        /// message is shown as it is. Returns true if the action finished without an error.
        /// </summary>
        public static bool Run(IWin32Window owner, Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(owner, "The database could not be reached.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException
                                       || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(owner, ex.Message, "Cannot continue",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return false;
        }

        private static string ColumnName(string header)
        {
            return "col" + header.Replace(" ", "").Replace("/", "");
        }
    }
}
