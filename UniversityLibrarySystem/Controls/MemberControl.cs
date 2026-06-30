using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Models.Enums;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class MemberControl : CrudPageControl
    {
        private readonly MemberService _memberService = new MemberService();

        private ModernTextBox txtFullName;
        private ModernTextBox txtEmail;
        private ModernTextBox txtPhone;
        private ComboBox cmbStatus;
        private ModernTextBox txtBorrowingLimit;

        private int selectedMemberId;

        public MemberControl()
        {
            BuildCrudLayout("Members", "Manage library members and borrowing limits.");

            BuildForm();
            BuildGrid();

            LoadMembers();

            RefreshEmptyState();
        }

        private void BuildForm()
        {
            AddLabel("Full Name", 20);
            txtFullName = AddTextBox("Enter full name", 45);

            AddLabel("Email", 95);
            txtEmail = AddTextBox("Enter email address", 120);

            AddLabel("Phone", 170);
            txtPhone = AddTextBox("Enter phone number", 195);

            AddLabel("Status", 245);
            cmbStatus = AddComboBox(270, "Active", "Suspended", "Inactive");

            AddLabel("Borrowing Limit", 320);
            txtBorrowingLimit = AddTextBox("Example: 3", 345);
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("MemberId", "ID");
            Grid.Columns.Add("FullName", "Full Name");
            Grid.Columns.Add("Email", "Email");
            Grid.Columns.Add("Phone", "Phone");
            Grid.Columns.Add("Status", "Status");
            Grid.Columns.Add("BorrowingLimit", "Limit");
            Grid.Columns.Add("ActiveLoans", "Active Loans");

            Grid.CellClick += Grid_CellClick;
        }

        private void LoadMembers()
        {
            Grid.Rows.Clear();

            foreach (Member member in _memberService.GetMembers())
            {
                Grid.Rows.Add(
                    member.MemberId,
                    member.FullName,
                    member.Email,
                    member.Phone,
                    member.Status.ToString(),
                    member.BorrowingLimit,
                    _memberService.GetActiveLoansCount(member.MemberId)
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            selectedMemberId = int.Parse(row.Cells["MemberId"].Value.ToString());

            txtFullName.TextValue = row.Cells["FullName"].Value.ToString();
            txtEmail.TextValue = row.Cells["Email"].Value.ToString();
            txtPhone.TextValue = row.Cells["Phone"].Value.ToString();
            txtBorrowingLimit.TextValue = row.Cells["BorrowingLimit"].Value.ToString();

            SelectStatus(row.Cells["Status"].Value.ToString());
        }

        protected override void OnSave()
        {
            Member member;

            if (!TryCreateMemberFromInputs(out member))
                return;

            ValidationResult result = _memberService.AddMember(member);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Member added successfully.");
            ClearInputs();
            LoadMembers();
        }

        protected override void OnUpdate()
        {
            if (selectedMemberId <= 0)
            {
                ToastService.Warning("Please select a member first.");
                return;
            }

            Member member;

            if (!TryCreateMemberFromInputs(out member))
                return;

            member.MemberId = selectedMemberId;

            ValidationResult result = _memberService.UpdateMember(member);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Member updated successfully.");
            ClearInputs();
            LoadMembers();
        }

        protected override void OnDelete()
        {
            if (selectedMemberId <= 0)
            {
                ToastService.Warning("Please select a member first.");
                return;
            }

            if (!ToastService.Confirm("Are you sure you want to delete this member?"))
                return;

            ValidationResult result = _memberService.DeleteMember(selectedMemberId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Member deleted successfully.");
            ClearInputs();
            LoadMembers();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (Member member in _memberService.GetMembers())
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    member.FullName.ToLower().Contains(keyword) ||
                    member.Email.ToLower().Contains(keyword) ||
                    member.Phone.ToLower().Contains(keyword) ||
                    member.Status.ToString().ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        member.MemberId,
                        member.FullName,
                        member.Email,
                        member.Phone,
                        member.Status.ToString(),
                        member.BorrowingLimit,
                        _memberService.GetActiveLoansCount(member.MemberId)
                    );
                }
            }

            RefreshEmptyState();
        }

        private bool TryCreateMemberFromInputs(out Member member)
        {
            member = new Member();

            if (!int.TryParse(txtBorrowingLimit.TextValue.Trim(), out int borrowingLimit))
            {
                ToastService.Warning("Borrowing limit must be a valid number.");
                return false;
            }

            member.FullName = txtFullName.TextValue.Trim();
            member.Email = txtEmail.TextValue.Trim();
            member.Phone = txtPhone.TextValue.Trim();
            member.Status = ParseStatus();
            member.BorrowingLimit = borrowingLimit;

            return true;
        }

        private MemberStatus ParseStatus()
        {
            string value = cmbStatus.SelectedItem.ToString();

            if (value == "Suspended")
                return MemberStatus.Suspended;

            if (value == "Inactive")
                return MemberStatus.Inactive;

            return MemberStatus.Active;
        }

        private void SelectStatus(string status)
        {
            for (int i = 0; i < cmbStatus.Items.Count; i++)
            {
                if (cmbStatus.Items[i].ToString() == status)
                {
                    cmbStatus.SelectedIndex = i;
                    return;
                }
            }

            cmbStatus.SelectedIndex = 0;
        }

        protected override void ClearInputs()
        {
            selectedMemberId = 0;

            txtFullName.TextValue = string.Empty;
            txtEmail.TextValue = string.Empty;
            txtPhone.TextValue = string.Empty;
            txtBorrowingLimit.TextValue = string.Empty;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            Grid.ClearSelection();
        }
    }
}