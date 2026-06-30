using System;
using System.Windows.Forms;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Forms;
using UniversityLibrarySystem.Services;

namespace UniversityLibrarySystem
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            GlobalExceptionHandler.Register();

            try
            {
                SqlDatabaseInitializer.EnsureCreated();

                DatabaseHealthService healthService = new DatabaseHealthService();


                if (!healthService.CanConnect(out string healthMessage))
                {
                    MessageBox.Show(
                        "Database connection failed:\n" + healthMessage,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }
            }
            catch (Exception ex)
            {
                new ErrorLogService().Log(ex, "Application Startup");

                MessageBox.Show(
                    "Application startup failed:\n" + ex.Message,
                    "Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            Application.Run(new LoginForm());
        }
    }
}