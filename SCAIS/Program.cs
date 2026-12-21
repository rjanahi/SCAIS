using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCAIS
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // When started from Visual Studio (bin\Debug), use the project's own Database.mdf,
            // the same file Server Explorer shows, instead of the copy in bin\Debug. Otherwise
            // new records would only exist in that copy. A copied bin folder still uses its own file.
            string projectFolder = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));
            if (System.IO.File.Exists(System.IO.Path.Combine(projectFolder, "SCAIS.csproj")) &&
                System.IO.File.Exists(System.IO.Path.Combine(projectFolder, "Database.mdf")))
                AppDomain.CurrentDomain.SetData("DataDirectory", projectFolder);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Every user starts at the single login screen, which opens the dashboard for their role.
            Application.Run(new SCAIS.Forms.LoginForm());
        }
    }
}