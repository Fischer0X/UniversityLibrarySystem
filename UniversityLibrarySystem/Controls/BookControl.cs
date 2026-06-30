using System;
using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class BookControl : CrudPageControl
    {
        private readonly CatalogService _catalogService = new CatalogService();

        private ModernTextBox txtISBN;
        private ModernTextBox txtTitle;
        private ModernTextBox txtPublisher;
        private ModernTextBox txtPublishYear;
        private ComboBox cmbCategory;

        private int selectedBookId;

        public BookControl()
        {
            BuildCrudLayout("Books", "Manage catalog books.");

            BuildForm();
            BuildGrid();

            LoadCategories();
            LoadBooks();

            RefreshEmptyState();
        }

        private void BuildForm()
        {
            AddLabel("ISBN", 20);
            txtISBN = AddTextBox("Enter ISBN", 45);

            AddLabel("Title", 95);
            txtTitle = AddTextBox("Enter book title", 120);

            AddLabel("Publisher", 170);
            txtPublisher = AddTextBox("Enter publisher", 195);

            AddLabel("Publish Year", 245);
            txtPublishYear = AddTextBox("Example: 2024", 270);

            AddLabel("Category", 320);
            cmbCategory = AddComboBox(345);
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("BookId", "ID");
            Grid.Columns.Add("ISBN", "ISBN");
            Grid.Columns.Add("Title", "Title");
            Grid.Columns.Add("Publisher", "Publisher");
            Grid.Columns.Add("PublishYear", "Year");
            Grid.Columns.Add("CategoryId", "CategoryId");
            Grid.Columns.Add("Category", "Category");

            Grid.Columns["CategoryId"].Visible = false;

            Grid.CellClick += Grid_CellClick;
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();

            foreach (Category category in _catalogService.GetCategories())
            {
                cmbCategory.Items.Add(new CategoryComboItem
                {
                    CategoryId = category.CategoryId,
                    Name = category.Name
                });
            }

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        private void LoadBooks()
        {
            Grid.Rows.Clear();

            foreach (Book book in _catalogService.GetBooks())
            {
                Grid.Rows.Add(
                    book.BookId,
                    book.ISBN,
                    book.Title,
                    book.Publisher,
                    book.PublishYear,
                    book.CategoryId,
                    _catalogService.GetCategoryName(book.CategoryId)
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            selectedBookId = int.Parse(row.Cells["BookId"].Value.ToString());

            txtISBN.TextValue = row.Cells["ISBN"].Value.ToString();
            txtTitle.TextValue = row.Cells["Title"].Value.ToString();
            txtPublisher.TextValue = row.Cells["Publisher"].Value.ToString();
            txtPublishYear.TextValue = row.Cells["PublishYear"].Value.ToString();

            int categoryId = int.Parse(row.Cells["CategoryId"].Value.ToString());

            SelectCategory(categoryId);
        }

        protected override void OnSave()
        {
            Book book;

            if (!TryCreateBookFromInputs(out book))
                return;

            ValidationResult result = _catalogService.AddBook(book);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Book added successfully.");
            ClearInputs();
            LoadBooks();
        }

        protected override void OnUpdate()
        {
            if (selectedBookId <= 0)
            {
                ToastService.Warning("Please select a book first.");
                return;
            }

            Book book;

            if (!TryCreateBookFromInputs(out book))
                return;

            book.BookId = selectedBookId;

            ValidationResult result = _catalogService.UpdateBook(book);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Book updated successfully.");
            ClearInputs();
            LoadBooks();
        }

        protected override void OnDelete()
        {
            if (selectedBookId <= 0)
            {
                ToastService.Warning("Please select a book first.");
                return;
            }

            if (!ToastService.Confirm("Are you sure you want to delete this book?"))
                return;

            ValidationResult result = _catalogService.DeleteBook(selectedBookId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Book deleted successfully.");
            ClearInputs();
            LoadBooks();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (Book book in _catalogService.GetBooks())
            {
                string categoryName = _catalogService.GetCategoryName(book.CategoryId);

                if (string.IsNullOrWhiteSpace(keyword) ||
                    book.ISBN.ToLower().Contains(keyword) ||
                    book.Title.ToLower().Contains(keyword) ||
                    book.Publisher.ToLower().Contains(keyword) ||
                    categoryName.ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        book.BookId,
                        book.ISBN,
                        book.Title,
                        book.Publisher,
                        book.PublishYear,
                        book.CategoryId,
                        categoryName
                    );
                }
            }

            RefreshEmptyState();
        }

        private bool TryCreateBookFromInputs(out Book book)
        {
            book = new Book();

            if (!int.TryParse(txtPublishYear.TextValue.Trim(), out int publishYear))
            {
                ToastService.Warning("Publish year must be a valid number.");
                return false;
            }

            CategoryComboItem selectedCategory = cmbCategory.SelectedItem as CategoryComboItem;

            if (selectedCategory == null)
            {
                ToastService.Warning("Please select a category.");
                return false;
            }

            book.ISBN = txtISBN.TextValue.Trim();
            book.Title = txtTitle.TextValue.Trim();
            book.Publisher = txtPublisher.TextValue.Trim();
            book.PublishYear = publishYear;
            book.CategoryId = selectedCategory.CategoryId;

            return true;
        }

        private void SelectCategory(int categoryId)
        {
            for (int i = 0; i < cmbCategory.Items.Count; i++)
            {
                CategoryComboItem item = cmbCategory.Items[i] as CategoryComboItem;

                if (item != null && item.CategoryId == categoryId)
                {
                    cmbCategory.SelectedIndex = i;
                    return;
                }
            }
        }

        protected override void ClearInputs()
        {
            selectedBookId = 0;

            txtISBN.TextValue = string.Empty;
            txtTitle.TextValue = string.Empty;
            txtPublisher.TextValue = string.Empty;
            txtPublishYear.TextValue = string.Empty;

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            Grid.ClearSelection();
        }

        private class CategoryComboItem
        {
            public int CategoryId { get; set; }

            public string Name { get; set; }

            public CategoryComboItem()
            {
                Name = string.Empty;
            }

            public override string ToString()
            {
                return Name;
            }
        }
    }
}