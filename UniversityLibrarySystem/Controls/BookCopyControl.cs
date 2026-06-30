using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Models.Enums;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class BookCopyControl : CrudPageControl
    {
        private readonly CatalogService _catalogService = new CatalogService();

        private ComboBox cmbBook;
        private ModernTextBox txtBarcode;
        private ModernTextBox txtShelfLocation;
        private ComboBox cmbStatus;

        private int selectedCopyId;

        public BookCopyControl()
        {
            BuildCrudLayout("Book Copies", "Manage physical book copies and barcodes.");

            BuildForm();
            BuildGrid();

            LoadBooks();
            LoadCopies();

            RefreshEmptyState();
        }

        private void BuildForm()
        {
            AddLabel("Book", 20);
            cmbBook = AddComboBox(45);

            AddLabel("Barcode", 95);
            txtBarcode = AddTextBox("Enter unique barcode", 120);

            AddLabel("Shelf Location", 170);
            txtShelfLocation = AddTextBox("Example: A-01", 195);

            AddLabel("Status", 245);
            cmbStatus = AddComboBox(270, "Available", "Borrowed", "Lost", "Damaged");
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("CopyId", "ID");
            Grid.Columns.Add("BookId", "BookId");
            Grid.Columns.Add("Book", "Book");
            Grid.Columns.Add("Barcode", "Barcode");
            Grid.Columns.Add("ShelfLocation", "Shelf");
            Grid.Columns.Add("Status", "Status");

            Grid.Columns["BookId"].Visible = false;

            Grid.CellClick += Grid_CellClick;
        }

        private void LoadBooks()
        {
            cmbBook.Items.Clear();

            foreach (Book book in _catalogService.GetBooks())
            {
                cmbBook.Items.Add(new BookComboItem
                {
                    BookId = book.BookId,
                    Title = book.Title
                });
            }

            if (cmbBook.Items.Count > 0)
                cmbBook.SelectedIndex = 0;
        }

        private void LoadCopies()
        {
            Grid.Rows.Clear();

            foreach (BookCopy copy in _catalogService.GetBookCopies())
            {
                Grid.Rows.Add(
                    copy.CopyId,
                    copy.BookId,
                    _catalogService.GetBookTitle(copy.BookId),
                    copy.Barcode,
                    copy.ShelfLocation,
                    copy.Status.ToString()
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            selectedCopyId = int.Parse(row.Cells["CopyId"].Value.ToString());

            int bookId = int.Parse(row.Cells["BookId"].Value.ToString());

            SelectBook(bookId);

            txtBarcode.TextValue = row.Cells["Barcode"].Value.ToString();
            txtShelfLocation.TextValue = row.Cells["ShelfLocation"].Value.ToString();

            string status = row.Cells["Status"].Value.ToString();
            SelectStatus(status);
        }

        protected override void OnSave()
        {
            BookCopy copy;

            if (!TryCreateCopyFromInputs(out copy))
                return;

            ValidationResult result = _catalogService.AddBookCopy(copy);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Book copy added successfully.");
            ClearInputs();
            LoadCopies();
        }

        protected override void OnUpdate()
        {
            if (selectedCopyId <= 0)
            {
                ToastService.Warning("Please select a book copy first.");
                return;
            }

            BookCopy copy;

            if (!TryCreateCopyFromInputs(out copy))
                return;

            copy.CopyId = selectedCopyId;

            ValidationResult result = _catalogService.UpdateBookCopy(copy);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Book copy updated successfully.");
            ClearInputs();
            LoadCopies();
        }

        protected override void OnDelete()
        {
            if (selectedCopyId <= 0)
            {
                ToastService.Warning("Please select a book copy first.");
                return;
            }

            if (!ToastService.Confirm("Are you sure you want to delete this book copy?"))
                return;

            ValidationResult result = _catalogService.DeleteBookCopy(selectedCopyId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Book copy deleted successfully.");
            ClearInputs();
            LoadCopies();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (BookCopy copy in _catalogService.GetBookCopies())
            {
                string bookTitle = _catalogService.GetBookTitle(copy.BookId);

                if (string.IsNullOrWhiteSpace(keyword) ||
                    bookTitle.ToLower().Contains(keyword) ||
                    copy.Barcode.ToLower().Contains(keyword) ||
                    copy.ShelfLocation.ToLower().Contains(keyword) ||
                    copy.Status.ToString().ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        copy.CopyId,
                        copy.BookId,
                        bookTitle,
                        copy.Barcode,
                        copy.ShelfLocation,
                        copy.Status.ToString()
                    );
                }
            }

            RefreshEmptyState();
        }

        private bool TryCreateCopyFromInputs(out BookCopy copy)
        {
            copy = new BookCopy();

            BookComboItem selectedBook = cmbBook.SelectedItem as BookComboItem;

            if (selectedBook == null)
            {
                ToastService.Warning("Please select a book.");
                return false;
            }

            copy.BookId = selectedBook.BookId;
            copy.Barcode = txtBarcode.TextValue.Trim();
            copy.ShelfLocation = txtShelfLocation.TextValue.Trim();
            copy.Status = ParseCopyStatus();

            return true;
        }

        private BookCopyStatus ParseCopyStatus()
        {
            string value = cmbStatus.SelectedItem.ToString();

            if (value == "Borrowed")
                return BookCopyStatus.Borrowed;

            if (value == "Lost")
                return BookCopyStatus.Lost;

            if (value == "Damaged")
                return BookCopyStatus.Damaged;

            return BookCopyStatus.Available;
        }

        private void SelectBook(int bookId)
        {
            for (int i = 0; i < cmbBook.Items.Count; i++)
            {
                BookComboItem item = cmbBook.Items[i] as BookComboItem;

                if (item != null && item.BookId == bookId)
                {
                    cmbBook.SelectedIndex = i;
                    return;
                }
            }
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
            selectedCopyId = 0;

            if (cmbBook.Items.Count > 0)
                cmbBook.SelectedIndex = 0;

            txtBarcode.TextValue = string.Empty;
            txtShelfLocation.TextValue = string.Empty;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            Grid.ClearSelection();
        }

        private class BookComboItem
        {
            public int BookId { get; set; }

            public string Title { get; set; }

            public BookComboItem()
            {
                Title = string.Empty;
            }

            public override string ToString()
            {
                return Title;
            }
        }
    }
}