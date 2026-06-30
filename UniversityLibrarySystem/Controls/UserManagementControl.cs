using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Security;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class UserManagementControl : CrudPageControl, IRefreshable
    {
        private readonly UserManagementService _userService = new UserManagementService();

        private ModernTextBox txtUsername;
        private ModernTextBox txtPassword;
        private ComboBox cmbRole;
        private ComboBox cmbStatus;

        private int selectedUserId;

        public UserManagementControl()
        {
            BuildCrudLayout("Users & Roles", "Manage system users, roles and access status.");

            BuildForm();
            BuildGrid();

            BtnSave.Text = "Create";
            BtnSave.IconImage = IconProvider.Load("save.png");

            BtnUpdate.Text = "Update";
            BtnUpdate.IconImage = IconProvider.Load("update.png");

            BtnDelete.Text = "Deactivate";
            BtnDelete.IconImage = IconProvider.Load("delete.png");

            RefreshData();
        }

        private void BuildForm()
        {
            AddLabel("Username", 20);
            txtUsername = AddTextBox("Enter username", 45);

            AddLabel("Password", 95);
            txtPassword = AddTextBox("Enter new password", 120);
            txtPassword.UseSystemPasswordChar = true;

            AddLabel("Role", 170);
            cmbRole = AddComboBox(195, "Administrator", "Librarian", "Member");

            AddLabel("Status", 245);
            cmbStatus = AddComboBox(270, "Active", "Inactive");
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("UserId", "ID");
            Grid.Columns.Add("Username", "Username");
            Grid.Columns.Add("Role", "Role");
            Grid.Columns.Add("IsActive", "Active");
            Grid.Columns.Add("CreatedAt", "Created At");

            Grid.CellClick += Grid_CellClick;
        }

        public void RefreshData()
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            Grid.Rows.Clear();

            foreach (User user in _userService.GetUsers())
            {
                Grid.Rows.Add(
                    user.UserId,
                    user.Username,
                    user.Role.ToString(),
                    user.IsActive ? "Yes" : "No",
                    user.CreatedAt.ToShortDateString()
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            selectedUserId = int.Parse(row.Cells["UserId"].Value.ToString());

            txtUsername.TextValue = row.Cells["Username"].Value.ToString();
            txtPassword.TextValue = string.Empty;

            SelectRole(row.Cells["Role"].Value.ToString());
            SelectStatus(row.Cells["IsActive"].Value.ToString());
        }

        protected override void OnSave()
        {
            UserRole role = GetSelectedRole();
            bool isActive = GetSelectedIsActive();

            ValidationResult result = _userService.CreateUser(
                txtUsername.TextValue.Trim(),
                txtPassword.TextValue,
                role,
                isActive
            );

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("User created successfully.");
            ClearInputs();
            LoadUsers();
        }

        protected override void OnUpdate()
        {
            if (selectedUserId <= 0)
            {
                ToastService.Warning("Please select a user first.");
                return;
            }

            UserRole role = GetSelectedRole();
            bool isActive = GetSelectedIsActive();

            ValidationResult result = _userService.UpdateUser(
                selectedUserId,
                txtUsername.TextValue.Trim(),
                txtPassword.TextValue,
                role,
                isActive
            );

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("User updated successfully.");
            ClearInputs();
            LoadUsers();
        }

        protected override void OnDelete()
        {
            if (selectedUserId <= 0)
            {
                ToastService.Warning("Please select a user first.");
                return;
            }

            if (!ToastService.Confirm("Do you want to deactivate this user?"))
                return;

            ValidationResult result = _userService.DeactivateUser(selectedUserId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("User deactivated successfully.");
            ClearInputs();
            LoadUsers();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (User user in _userService.GetUsers())
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    user.Username.ToLower().Contains(keyword) ||
                    user.Role.ToString().ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        user.UserId,
                        user.Username,
                        user.Role.ToString(),
                        user.IsActive ? "Yes" : "No",
                        user.CreatedAt.ToShortDateString()
                    );
                }
            }

            RefreshEmptyState();
        }

        protected override void ClearInputs()
        {
            selectedUserId = 0;

            txtUsername.TextValue = string.Empty;
            txtPassword.TextValue = string.Empty;

            if (cmbRole.Items.Count > 0)
                cmbRole.SelectedIndex = 0;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            Grid.ClearSelection();
        }

        private UserRole GetSelectedRole()
        {
            string role = cmbRole.SelectedItem == null
                ? "Member"
                : cmbRole.SelectedItem.ToString();

            if (role == "Administrator")
                return UserRole.Administrator;

            if (role == "Librarian")
                return UserRole.Librarian;

            return UserRole.Member;
        }

        private bool GetSelectedIsActive()
        {
            if (cmbStatus.SelectedItem == null)
                return true;

            return cmbStatus.SelectedItem.ToString() == "Active";
        }

        private void SelectRole(string role)
        {
            for (int i = 0; i < cmbRole.Items.Count; i++)
            {
                if (cmbRole.Items[i].ToString() == role)
                {
                    cmbRole.SelectedIndex = i;
                    return;
                }
            }

            cmbRole.SelectedIndex = 0;
        }

        private void SelectStatus(string status)
        {
            if (status == "No")
                cmbStatus.SelectedIndex = 1;
            else
                cmbStatus.SelectedIndex = 0;
        }
    }
}