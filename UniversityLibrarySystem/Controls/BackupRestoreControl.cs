using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class BackupRestoreControl : CrudPageControl, IRefreshable
    {
        private readonly BackupService _backupService = new BackupService();

        private ModernTextBox txtBackupPath;

        private int selectedBackupId;

        public BackupRestoreControl()
        {
            BuildCrudLayout("Backup & Restore", "Create and restore SQL Server database backups.");

            BuildForm();
            BuildGrid();

            BtnSave.Text = "Create Backup";
            BtnSave.IconImage = IconProvider.Load("backup.png");

            BtnUpdate.Text = "Restore";
            BtnUpdate.IconImage = IconProvider.Load("update.png");

            BtnDelete.Visible = false;

            RefreshData();
        }

        private void BuildForm()
        {
            AddLabel("Backup Folder", 20);
            txtBackupPath = AddTextBox("Select backup folder", 45);

            ModernButton btnBrowse = UiFactory.SecondaryButton("Browse");
            btnBrowse.IconImage = IconProvider.Load("search.png");
            btnBrowse.Left = 18;
            btnBrowse.Top = 100;
            btnBrowse.Width = 140;

            btnBrowse.Click += delegate
            {
                using (FolderBrowserDialog dialog = new FolderBrowserDialog())
                {
                    dialog.Description = "Select backup folder";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        txtBackupPath.TextValue = dialog.SelectedPath;
                    }
                }
            };

            FormCard.Controls.Add(btnBrowse);
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("BackupId", "ID");
            Grid.Columns.Add("FileName", "File Name");
            Grid.Columns.Add("BackupPath", "Path");
            Grid.Columns.Add("CreatedAt", "Created At");
            Grid.Columns.Add("CreatedBy", "Created By");
            Grid.Columns.Add("Status", "Status");

            Grid.CellClick += Grid_CellClick;
        }

        public void RefreshData()
        {
            LoadBackups();
        }

        private void LoadBackups()
        {
            Grid.Rows.Clear();

            foreach (BackupRecord record in _backupService.GetBackupRecords())
            {
                Grid.Rows.Add(
                    record.BackupId,
                    record.FileName,
                    record.BackupPath,
                    record.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    record.CreatedBy,
                    record.Status
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            selectedBackupId = int.Parse(row.Cells["BackupId"].Value.ToString());
            txtBackupPath.TextValue = row.Cells["BackupPath"].Value.ToString();
        }

        protected override void OnSave()
        {
            ValidationResult result = _backupService.CreateBackup(txtBackupPath.TextValue.Trim());

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                LoadBackups();
                return;
            }

            ToastService.Info("Backup created successfully.");

            ClearInputs();
            LoadBackups();
        }

        protected override void OnUpdate()
        {
            if (selectedBackupId <= 0)
            {
                ToastService.Warning("Please select a backup record first.");
                return;
            }

            if (!ToastService.Confirm("Restore will replace current database data. Continue?"))
                return;

            ValidationResult result = _backupService.RestoreBackup(selectedBackupId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                LoadBackups();
                return;
            }

            ToastService.Info("Database restored successfully. Please restart the application.");

            ClearInputs();
            LoadBackups();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (BackupRecord record in _backupService.GetBackupRecords())
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    record.FileName.ToLower().Contains(keyword) ||
                    record.BackupPath.ToLower().Contains(keyword) ||
                    record.CreatedBy.ToLower().Contains(keyword) ||
                    record.Status.ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        record.BackupId,
                        record.FileName,
                        record.BackupPath,
                        record.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                        record.CreatedBy,
                        record.Status
                    );
                }
            }

            RefreshEmptyState();
        }

        protected override void ClearInputs()
        {
            selectedBackupId = 0;
            txtBackupPath.TextValue = string.Empty;
            Grid.ClearSelection();
        }
    }
}