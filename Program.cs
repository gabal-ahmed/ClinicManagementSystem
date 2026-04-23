using ClinicManagementSystem.Database;
using ClinicManagementSystem.Forms;

namespace ClinicManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            if (!DatabaseHelper.TestConnection())
            {
                var result = MessageBox.Show(
                    "Cannot connect to the database.\n\n" +
                    "Default connection: (localdb)\\MSSQLLocalDB\n\n" +
                    "Make sure SQL Server LocalDB is installed and run:\n" +
                    "Database/clinic_db.sql\n\n" +
                    "Do you want to continue anyway?",
                    "Database Connection Error",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                    return;
            }

            Application.Run(new MainForm());
        }
    }
}
