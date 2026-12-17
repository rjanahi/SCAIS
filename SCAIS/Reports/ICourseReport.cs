using System.Collections.Generic;

namespace SCAIS.Reports
{
    /// <summary>
    /// Contract for every course progression report the adviser can generate.
    /// The Reports tab only talks to this interface, so it can run any report the same way
    /// (polymorphism): adding a new report means adding a new class, not changing the screen.
    /// </summary>
    public interface ICourseReport
    {
        /// <summary>Name shown in the report picker.</summary>
        string Title { get; }

        /// <summary>Builds the report for one student from their enrollment history.</summary>
        ReportResult Build(Student student, List<Enrollment> record);
    }
}
