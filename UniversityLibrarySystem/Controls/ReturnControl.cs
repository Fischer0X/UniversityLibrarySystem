using System;
using System.Windows.Forms;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class ReturnControl : CrudPageControl
    {
        private readonly CirculationService _circulationService = new CirculationService();

        private ModernTextBox txtBarcode;
        private ModernTextBox txtMemberName;
        private ModernTextBox txtBookTitle;
        private ModernTextBox txtFineAmount;
        private DateTimePicker dtpReturnDate;

        public ReturnControl()
        {
            BuildCrudLayout("Return Book", "Return a borrowed copy and calculate overdue fine.");

            BuildForm();
            BuildGrid();

            LoadActiveLoans();

            BtnSave.Text = "Return";
            BtnSave.IconImage = IconProvider.Load("return-book.png");

            BtnUpdate.Visible = false;
            BtnDelete.Visible = false;

            RefreshEmptyState();
        }

        private void BuildForm()
        {
            AddLabel("Copy Barcode", 20);
            txtBarcode = AddTextBox("Enter borrowed copy barcode", 45);

            AddLabel("Member Name", 95);
            txtMemberName = AddTextBox("Readonly", 120);
            txtMemberName.ReadOnly = true;

            AddLabel("Book Title", 170);
            txtBookTitle = AddTextBox("Readonly", 195);
            txtBookTitle.ReadOnly = true;

            AddLabel("Return Date", 245);
            dtpReturnDate = AddDatePicker(270);
            dtpReturnDate.ValueChanged += delegate
            {
                UpdateEstimatedFine();
            };

            AddLabel("Fine Amount", 320);
            txtFineAmount = AddTextBox("0.00", 345);
            txtFineAmount.ReadOnly = true;
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("LoanId", "Loan ID");
            Grid.Columns.Add("Member", "Member");
            Grid.Columns.Add("Book", "Book");
            Grid.Columns.Add("Barcode", "Barcode");
            Grid.Columns.Add("DueDate", "Due Date");
            Grid.Columns.Add("Fine", "Estimated Fine");

            Grid.CellClick += Grid_CellClick;
        }

        private void LoadActiveLoans()
        {
            Grid.Rows.Clear();

            foreach (var loan in _circulationService.GetActiveLoans())
            {
                Grid.Rows.Add(
                    loan.LoanId,
                    loan.MemberName,
                    loan.BookTitle,
                    loan.Barcode,
                    loan.DueDate.ToShortDateString(),
                    loan.EstimatedFine.ToString("0.00")
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            txtBarcode.TextValue = row.Cells["Barcode"].Value.ToString();
            txtMemberName.TextValue = row.Cells["Member"].Value.ToString();
            txtBookTitle.TextValue = row.Cells["Book"].Value.ToString();

            UpdateEstimatedFine();
        }

        protected override void OnSave()
        {
            ValidationResult result = _circulationService.ReturnBook(
                txtBarcode.TextValue.Trim(),
                dtpReturnDate.Value
            );

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Book returned successfully.");

            ClearInputs();
            LoadActiveLoans();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (var loan in _circulationService.GetActiveLoans())
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    loan.MemberName.ToLower().Contains(keyword) ||
                    loan.BookTitle.ToLower().Contains(keyword) ||
                    loan.Barcode.ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        loan.LoanId,
                        loan.MemberName,
                        loan.BookTitle,
                        loan.Barcode,
                        loan.DueDate.ToShortDateString(),
                        loan.EstimatedFine.ToString("0.00")
                    );
                }
            }

            RefreshEmptyState();
        }

        private void UpdateEstimatedFine()
        {
            decimal fine = _circulationService.EstimateFine(
                txtBarcode.TextValue.Trim(),
                dtpReturnDate.Value
            );

            txtFineAmount.TextValue = fine.ToString("0.00");
        }

        protected override void ClearInputs()
        {
            txtBarcode.TextValue = string.Empty;
            txtMemberName.TextValue = string.Empty;
            txtBookTitle.TextValue = string.Empty;
            txtFineAmount.TextValue = "0.00";
            dtpReturnDate.Value = DateTime.Now;
            Grid.ClearSelection();
        }
    }
}