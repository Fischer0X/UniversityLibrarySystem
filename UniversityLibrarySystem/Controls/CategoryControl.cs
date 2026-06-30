using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class CategoryControl : CrudPageControl
    {
        private readonly CatalogService _catalogService = new CatalogService();

        private ModernTextBox txtName;
        private ModernTextBox txtDescription;

        private int selectedCategoryId;

        public CategoryControl()
        {
            BuildCrudLayout("Categories", "Manage book categories.");

            BuildForm();
            BuildGrid();

            LoadCategories();
            RefreshEmptyState();
        }

        private void BuildForm()
        {
            AddLabel("Category Name", 20);
            txtName = AddTextBox("Enter category name", 45);

            AddLabel("Description", 95);
            txtDescription = AddTextBox("Enter description", 120);
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("CategoryId", "ID");
            Grid.Columns.Add("Name", "Name");
            Grid.Columns.Add("Description", "Description");

            Grid.CellClick += Grid_CellClick;
        }

        private void LoadCategories()
        {
            Grid.Rows.Clear();

            foreach (Category category in _catalogService.GetCategories())
            {
                Grid.Rows.Add(
                    category.CategoryId,
                    category.Name,
                    category.Description
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            selectedCategoryId = int.Parse(row.Cells["CategoryId"].Value.ToString());
            txtName.TextValue = row.Cells["Name"].Value.ToString();
            txtDescription.TextValue = row.Cells["Description"].Value.ToString();
        }

        protected override void OnSave()
        {
            Category category = new Category
            {
                Name = txtName.TextValue.Trim(),
                Description = txtDescription.TextValue.Trim()
            };

            ValidationResult result = _catalogService.AddCategory(category);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Category added successfully.");
            ClearInputs();
            LoadCategories();
        }

        protected override void OnUpdate()
        {
            if (selectedCategoryId <= 0)
            {
                ToastService.Warning("Please select a category first.");
                return;
            }

            Category category = new Category
            {
                CategoryId = selectedCategoryId,
                Name = txtName.TextValue.Trim(),
                Description = txtDescription.TextValue.Trim()
            };

            ValidationResult result = _catalogService.UpdateCategory(category);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Category updated successfully.");
            ClearInputs();
            LoadCategories();
        }

        protected override void OnDelete()
        {
            if (selectedCategoryId <= 0)
            {
                ToastService.Warning("Please select a category first.");
                return;
            }

            if (!ToastService.Confirm("Are you sure you want to delete this category?"))
                return;

            ValidationResult result = _catalogService.DeleteCategory(selectedCategoryId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Category deleted successfully.");
            ClearInputs();
            LoadCategories();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (Category category in _catalogService.GetCategories())
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    category.Name.ToLower().Contains(keyword) ||
                    category.Description.ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        category.CategoryId,
                        category.Name,
                        category.Description
                    );
                }
            }

            RefreshEmptyState();
        }

        protected override void ClearInputs()
        {
            selectedCategoryId = 0;
            txtName.TextValue = string.Empty;
            txtDescription.TextValue = string.Empty;
            Grid.ClearSelection();
        }
    }
}