using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class ReportsControl : BasePageControl, IRefreshable
    {
        private readonly ReportService _reportService = new ReportService();
        private readonly ReportExportService _exportService = new ReportExportService();

        private ComboBox cmbReportType;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private DataGridView grid;
        private EmptyStateControl emptyState;

        private ModernButton btnGenerate;
        private ModernButton btnExport;

        private DataTable currentReportTable;

        public ReportsControl()
        {
            SetHeader(
                "Reports",
                "Generate inventory, loan, overdue, fine, reservation and member activity reports."
            );

            BuildUi();
            GenerateReport();
        }

        private void BuildUi()
        {
            RoundedPanel filterCard = UiFactory.Card();
            filterCard.Dock = DockStyle.Top;
            filterCard.Height = 130;

            Label lblType = UiFactory.Label("Report Type");
            lblType.Left = 20;
            lblType.Top = 18;

            cmbReportType = UiFactory.ComboBox();
            cmbReportType.Left = 20;
            cmbReportType.Top = 45;
            cmbReportType.Width = 260;

            cmbReportType.Items.AddRange(new object[]
            {
                "Inventory Report",
                "Active Loans",
                "Overdue Loans",
                "Fines Report",
                "Reservations Report",
                "Member Activity"
            });

            if (cmbReportType.Items.Count > 0)
                cmbReportType.SelectedIndex = 0;

            Label lblFrom = UiFactory.Label("From Date");
            lblFrom.Left = 310;
            lblFrom.Top = 18;

            dtpFrom = new DateTimePicker
            {
                Left = 310,
                Top = 45,
                Width = 170,
                Font = Theme.NormalFont,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddMonths(-1)
            };

            Label lblTo = UiFactory.Label("To Date");
            lblTo.Left = 510;
            lblTo.Top = 18;

            dtpTo = new DateTimePicker
            {
                Left = 510,
                Top = 45,
                Width = 170,
                Font = Theme.NormalFont,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };

            btnGenerate = UiFactory.PrimaryButton("Generate");
            btnGenerate.IconImage = IconProvider.Load("reports.png");
            btnGenerate.RotateIconOnHover = false;
            btnGenerate.Left = 720;
            btnGenerate.Top = 40;
            btnGenerate.Width = 140;
            btnGenerate.Click += delegate
            {
                GenerateReport();
            };

            btnExport = UiFactory.SecondaryButton("Export");
            btnExport.IconImage = IconProvider.Load("backup.png");
            btnExport.RotateIconOnHover = false;
            btnExport.Left = 875;
            btnExport.Top = 40;
            btnExport.Width = 120;
            btnExport.Click += delegate
            {
                ExportCurrentReport();
            };

            filterCard.Controls.Add(lblType);
            filterCard.Controls.Add(cmbReportType);
            filterCard.Controls.Add(lblFrom);
            filterCard.Controls.Add(dtpFrom);
            filterCard.Controls.Add(lblTo);
            filterCard.Controls.Add(dtpTo);
            filterCard.Controls.Add(btnGenerate);
            filterCard.Controls.Add(btnExport);

            RoundedPanel resultCard = UiFactory.Card();
            resultCard.Dock = DockStyle.Fill;
            resultCard.Margin = new Padding(0, 20, 0, 0);

            grid = UiFactory.Grid();
            grid.Dock = DockStyle.Fill;
            grid.AutoGenerateColumns = true;

            emptyState = new EmptyStateControl
            {
                Dock = DockStyle.Fill
            };
            emptyState.SetText(
                "No report data",
                "Choose a report type and click Generate to show results."
            );

            resultCard.Controls.Add(grid);
            resultCard.Controls.Add(emptyState);

            BodyPanel.Controls.Add(resultCard);
            BodyPanel.Controls.Add(filterCard);

            filterCard.Resize += delegate
            {
                LayoutFilterControls(filterCard);
            };

            LayoutFilterControls(filterCard);
        }

        public void RefreshData()
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            if (cmbReportType.SelectedItem == null)
            {
                ToastService.Warning("Please select a report type.");
                return;
            }

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                ToastService.Warning("From Date cannot be after To Date.");
                return;
            }

            string reportType = cmbReportType.SelectedItem.ToString();

            try
            {
                currentReportTable = _reportService.GenerateReport(
                    reportType,
                    dtpFrom.Value.Date,
                    dtpTo.Value.Date
                );
            }
            catch (Exception ex)
            {
                currentReportTable = new DataTable();
                ToastService.Error("Error generating report:\n" + ex.Message);
            }

            grid.SuspendLayout();

            try
            {
                grid.DataSource = null;
                grid.Columns.Clear();
                grid.DataSource = currentReportTable;
                grid.ClearSelection();
            }
            finally
            {
                grid.ResumeLayout();
            }

            RefreshEmptyState(currentReportTable);
        }

        private void ExportCurrentReport()
        {
            if (currentReportTable == null || currentReportTable.Rows.Count == 0)
            {
                ToastService.Warning("There is no report data to export.");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "Library_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                ValidationResult result = _exportService.ExportToCsv(currentReportTable, dialog.FileName);

                if (!result.IsValid)
                {
                    ToastService.Error(result.GetErrorMessage());
                    return;
                }

                ToastService.Info("Report exported successfully.");
            }
        }

        private void RefreshEmptyState(DataTable table)
        {
            bool isEmpty = table == null || table.Rows.Count == 0;

            emptyState.Visible = isEmpty;

            if (isEmpty)
                emptyState.BringToFront();
            else
                grid.BringToFront();
        }

        private void LayoutFilterControls(Control parent)
        {
            int availableWidth = parent.Width;

            if (availableWidth <= 0)
                return;

            btnExport.Left = availableWidth - btnExport.Width - 20;
            btnExport.Top = 42;

            btnGenerate.Left = btnExport.Left - btnGenerate.Width - 15;
            btnGenerate.Top = 42;
        }
    }
}