using System.Data;

namespace SCAIS.Reports
{
    /// <summary>
    /// The output of a report: a table for the grid and a one-line summary.
    /// Both are read-only from outside, so a screen cannot change a finished report.
    /// </summary>
    public sealed class ReportResult
    {
        private readonly DataTable table;
        private readonly string summary;

        public ReportResult(DataTable table, string summary)
        {
            this.table = table;
            this.summary = summary ?? "";
        }

        /// <summary>Rows to display in the report grid.</summary>
        public DataTable Table
        {
            get { return table; }
        }

        /// <summary>Totals shown under the grid.</summary>
        public string Summary
        {
            get { return summary; }
        }
    }
}
