using System;
using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class LoanControl : CrudPageControl
    {
        private readonly MemberService _memberService = new MemberService();
        private readonly CirculationService _circulationService = new CirculationService();

        private ComboBox cmbMember;
        private ModernTextBox txtBarcode;
        private DateTimePicker dtpIssueDate;
        private DateTimePicker dtpDueDate;

        public LoanControl()
        {
            BuildCrudLayout("Issue Loan", "Borrow an available physical book copy.");

            BuildForm();
            BuildGrid();

            LoadMembers();
            LoadActiveLoans();

            BtnSave.Text = "Issue";
            BtnSave.IconImage = IconProvider.Load("issue-loan.png");

            BtnUpdate.Visible = false;
            BtnDelete.Visible = false;

            RefreshEmptyState();
        }

        private void BuildForm()
        {
            AddLabel("Member", 20);
            cmbMember = AddComboBox(45);

            AddLabel("Copy Barcode", 95);
            txtBarcode = AddTextBox("Enter copy barcode", 120);

            AddLabel("Issue Date", 170);
            dtpIssueDate = AddDatePicker(195);

            AddLabel("Due Date", 245);
            dtpDueDate = AddDatePicker(270);

            dtpIssueDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(14);
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("LoanId", "Loan ID");
            Grid.Columns.Add("Member", "Member");
            Grid.Columns.Add("Book", "Book");
            Grid.Columns.Add("Barcode", "Barcode");
            Grid.Columns.Add("IssueDate", "Issue Date");
            Grid.Columns.Add("DueDate", "Due Date");
            Grid.Columns.Add("Status", "Status");
        }

        private void LoadMembers()
        {
            cmbMember.Items.Clear();

            foreach (Member member in _memberService.GetMembers())
            {
                cmbMember.Items.Add(new MemberComboItem
                {
                    MemberId = member.MemberId,
                    FullName = member.FullName
                });
            }

            if (cmbMember.Items.Count > 0)
                cmbMember.SelectedIndex = 0;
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
                    loan.IssueDate.ToShortDateString(),
                    loan.DueDate.ToShortDateString(),
                    loan.Status
                );
            }

            RefreshEmptyState();
        }

        protected override void OnSave()
        {
            MemberComboItem member = cmbMember.SelectedItem as MemberComboItem;

            if (member == null)
            {
                ToastService.Warning("Please select a member.");
                return;
            }

            int librarianId = 1;

            ValidationResult result = _circulationService.IssueLoan(
                member.MemberId,
                txtBarcode.TextValue.Trim(),
                librarianId,
                dtpIssueDate.Value,
                dtpDueDate.Value
            );

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Loan issued successfully.");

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
                        loan.IssueDate.ToShortDateString(),
                        loan.DueDate.ToShortDateString(),
                        loan.Status
                    );
                }
            }

            RefreshEmptyState();
        }

        protected override void ClearInputs()
        {
            if (cmbMember.Items.Count > 0)
                cmbMember.SelectedIndex = 0;

            txtBarcode.TextValue = string.Empty;
            dtpIssueDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(14);
            Grid.ClearSelection();
        }

        private class MemberComboItem
        {
            public int MemberId { get; set; }

            public string FullName { get; set; }

            public MemberComboItem()
            {
                FullName = string.Empty;
            }

            public override string ToString()
            {
                return FullName;
            }
        }
    }
}