using System;
using System.Threading;
using System.Windows.Forms;
using UniversityLibrarySystem.UI;

namespace UniversityLibrarySystem.Services
{
    public static class GlobalExceptionHandler
    {
        private static readonly ErrorLogService _errorLogService = new ErrorLogService();

        public static void Register()
        {
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception, "UI Thread");
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception exception)
            {
                HandleException(exception, "AppDomain");
            }
        }

        private static void HandleException(Exception exception, string source)
        {
            _errorLogService.Log(exception, source);

            ToastService.Error(
                "An unexpected error occurred.\n\n" +
                exception.Message +
                "\n\nThe error has been logged."
            );
        }
    }
}