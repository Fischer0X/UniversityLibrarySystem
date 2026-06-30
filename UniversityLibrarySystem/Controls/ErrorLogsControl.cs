using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;

namespace UniversityLibrarySystem.Controls
{
    public class ErrorLogsControl : BasePageControl, IRefreshable
    {
        private readonly ErrorLogService _errorLogService = new ErrorLogService();

        private DataGridView grid;

        public ErrorLogsControl()
        {
            SetHeader("Error Logs", "View recent application errors and technical diagnostics.");

            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            RoundedPanel card = UiFactory.Card();
            card.Dock = DockStyle.Fill;

            grid = UiFactory.Grid();

            grid.Columns.Add("ErrorLogId", "ID");
            grid.Columns.Add("Source", "Source");
            grid.Columns.Add("Message", "Message");
            grid.Columns.Add("UserName", "User");
            grid.Columns.Add("CreatedAt", "Created At");

            card.Controls.Add(grid);

            BodyPanel.Controls.Add(card);
        }

        public void RefreshData()
        {
            grid.Rows.Clear();

            foreach (ErrorLog error in _errorLogService.GetRecentErrors())
            {
                grid.Rows.Add(
                    error.ErrorLogId,
                    error.Source,
                    error.Message,
                    error.UserName,
                    error.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                );
            }
        }
    }
}