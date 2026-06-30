using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class AuthorControl : CrudPageControl
    {
        private readonly CatalogService _catalogService = new CatalogService();

        private ModernTextBox txtFullName;
        private ModernTextBox txtBiography;

        private int selectedAuthorId;

        public AuthorControl()
        {
            BuildCrudLayout("Authors", "Manage book authors.");

            BuildForm();
            BuildGrid();

            LoadAuthors();
            RefreshEmptyState();
        }

        private void BuildForm()
        {
            AddLabel("Full Name", 20);
            txtFullName = AddTextBox("Enter author full name", 45);

            AddLabel("Biography", 95);
            txtBiography = AddTextBox("Enter short biography", 120);
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("AuthorId", "ID");
            Grid.Columns.Add("FullName", "Full Name");
            Grid.Columns.Add("Biography", "Biography");

            Grid.CellClick += Grid_CellClick;
        }

        private void LoadAuthors()
        {
            Grid.Rows.Clear();

            foreach (Author author in _catalogService.GetAuthors())
            {
                Grid.Rows.Add(
                    author.AuthorId,
                    author.FullName,
                    author.Biography
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            selectedAuthorId = int.Parse(row.Cells["AuthorId"].Value.ToString());
            txtFullName.TextValue = row.Cells["FullName"].Value.ToString();
            txtBiography.TextValue = row.Cells["Biography"].Value.ToString();
        }

        protected override void OnSave()
        {
            Author author = new Author
            {
                FullName = txtFullName.TextValue.Trim(),
                Biography = txtBiography.TextValue.Trim()
            };

            ValidationResult result = _catalogService.AddAuthor(author);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Author added successfully.");
            ClearInputs();
            LoadAuthors();
        }

        protected override void OnUpdate()
        {
            if (selectedAuthorId <= 0)
            {
                ToastService.Warning("Please select an author first.");
                return;
            }

            Author author = new Author
            {
                AuthorId = selectedAuthorId,
                FullName = txtFullName.TextValue.Trim(),
                Biography = txtBiography.TextValue.Trim()
            };

            ValidationResult result = _catalogService.UpdateAuthor(author);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Author updated successfully.");
            ClearInputs();
            LoadAuthors();
        }

        protected override void OnDelete()
        {
            if (selectedAuthorId <= 0)
            {
                ToastService.Warning("Please select an author first.");
                return;
            }

            if (!ToastService.Confirm("Are you sure you want to delete this author?"))
                return;

            ValidationResult result = _catalogService.DeleteAuthor(selectedAuthorId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Author deleted successfully.");
            ClearInputs();
            LoadAuthors();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (Author author in _catalogService.GetAuthors())
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    author.FullName.ToLower().Contains(keyword) ||
                    author.Biography.ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        author.AuthorId,
                        author.FullName,
                        author.Biography
                    );
                }
            }

            RefreshEmptyState();
        }

        protected override void ClearInputs()
        {
            selectedAuthorId = 0;
            txtFullName.TextValue = string.Empty;
            txtBiography.TextValue = string.Empty;
            Grid.ClearSelection();
        }
    }
}