using System.Windows.Forms;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class FineControl : CrudPageControl
    {
        private readonly FineService _fineService = new FineService();

        private ComboBox cmbFilter;
        private ModernTextBox txtSearch;

        private int selectedFineId;

        public FineControl()
        {
            BuildCrudLayout("Fines", "Manage overdue fines and payments.");

            BuildForm();
            BuildGrid();

            LoadFines();

            BtnSave.Text = "Mark Paid";
            BtnSave.IconImage = IconProvider.Load("save.png");

            BtnUpdate.Text = "Waive";
            BtnUpdate.IconImage = IconProvider.Load("update.png");

            BtnDelete.Visible = false;

            RefreshEmptyState();
        }

        private void BuildForm()
        {
            AddLabel("Filter", 20);
            cmbFilter = AddComboBox(45, "All", "Paid", "Unpaid", "Waived");

            AddLabel("Search", 95);
            txtSearch = AddTextBox("Search member, book or fine ID", 120);
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("FineId", "Fine ID");
            Grid.Columns.Add("LoanId", "Loan ID");
            Grid.Columns.Add("Member", "Member");
            Grid.Columns.Add("Book", "Book");
            Grid.Columns.Add("Amount", "Amount");
            Grid.Columns.Add("Status", "Status");

            Grid.CellClick += Grid_CellClick;
        }

        private void LoadFines()
        {
            Grid.Rows.Clear();

            foreach (var fine in _fineService.GetFines())
            {
                Grid.Rows.Add(
                    fine.FineId,
                    fine.LoanId,
                    fine.MemberName,
                    fine.BookTitle,
                    fine.Amount.ToString("0.00"),
                    fine.Status
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedFineId = int.Parse(Grid.Rows[e.RowIndex].Cells["FineId"].Value.ToString());
        }

        protected override void OnSave()
        {
            if (selectedFineId <= 0)
            {
                ToastService.Warning("Please select a fine first.");
                return;
            }

            ValidationResult result = _fineService.MarkAsPaid(selectedFineId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Fine marked as paid.");
            selectedFineId = 0;
            LoadFines();
        }

        protected override void OnUpdate()
        {
            if (selectedFineId <= 0)
            {
                ToastService.Warning("Please select a fine first.");
                return;
            }

            ValidationResult result = _fineService.WaiveFine(selectedFineId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Fine waived successfully.");
            selectedFineId = 0;
            LoadFines();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();
            string filter = cmbFilter.SelectedItem.ToString();

            Grid.Rows.Clear();

            foreach (var fine in _fineService.GetFines())
            {
                bool matchFilter =
                    filter == "All" ||
                    fine.Status == filter;

                bool matchKeyword =
                    string.IsNullOrWhiteSpace(keyword) ||
                    fine.MemberName.ToLower().Contains(keyword) ||
                    fine.BookTitle.ToLower().Contains(keyword) ||
                    fine.FineId.ToString().Contains(keyword);

                if (matchFilter && matchKeyword)
                {
                    Grid.Rows.Add(
                        fine.FineId,
                        fine.LoanId,
                        fine.MemberName,
                        fine.BookTitle,
                        fine.Amount.ToString("0.00"),
                        fine.Status
                    );
                }
            }

            RefreshEmptyState();
        }

        protected override void ClearInputs()
        {
            selectedFineId = 0;

            if (cmbFilter.Items.Count > 0)
                cmbFilter.SelectedIndex = 0;

            txtSearch.TextValue = string.Empty;
            Grid.ClearSelection();
        }
    }
}