using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class ReservationControl : CrudPageControl, IRefreshable
    {
        private readonly MemberService _memberService = new MemberService();
        private readonly CatalogService _catalogService = new CatalogService();
        private readonly ReservationService _reservationService = new ReservationService();

        private ComboBox cmbMember;
        private ComboBox cmbBook;

        private int selectedReservationId;

        public ReservationControl()
        {
            BuildCrudLayout("Reservations", "Manage reservation queue and availability alerts.");

            BuildForm();
            BuildGrid();

            BtnSave.Text = "Create";
            BtnSave.IconImage = IconProvider.Load("reservations.png");

            BtnUpdate.Text = "Confirm";
            BtnUpdate.IconImage = IconProvider.Load("update.png");

            BtnDelete.Text = "Cancel";
            BtnDelete.IconImage = IconProvider.Load("delete.png");

            RefreshData();
        }

        private void BuildForm()
        {
            AddLabel("Member", 20);
            cmbMember = AddComboBox(45);

            AddLabel("Book", 95);
            cmbBook = AddComboBox(120);
        }

        private void BuildGrid()
        {
            Grid.Columns.Clear();

            Grid.Columns.Add("ReservationId", "ID");
            Grid.Columns.Add("MemberId", "MemberId");
            Grid.Columns.Add("Member", "Member");
            Grid.Columns.Add("BookId", "BookId");
            Grid.Columns.Add("Book", "Book");
            Grid.Columns.Add("ReservedAt", "Reserved At");
            Grid.Columns.Add("ExpiresAt", "Expires At");
            Grid.Columns.Add("Status", "Status");

            Grid.Columns["MemberId"].Visible = false;
            Grid.Columns["BookId"].Visible = false;

            Grid.CellClick += Grid_CellClick;
        }

        public void RefreshData()
        {
            LoadMembers();
            LoadBooks();
            LoadReservations();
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

        private void LoadReservations()
        {
            Grid.Rows.Clear();

            foreach (var item in _reservationService.GetReservationItems())
            {
                Grid.Rows.Add(
                    item.ReservationId,
                    item.MemberId,
                    item.MemberName,
                    item.BookId,
                    item.BookTitle,
                    item.ReservedAt.ToShortDateString(),
                    item.ExpiresAt.ToShortDateString(),
                    item.Status
                );
            }

            RefreshEmptyState();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = Grid.Rows[e.RowIndex];

            selectedReservationId = int.Parse(row.Cells["ReservationId"].Value.ToString());

            int memberId = int.Parse(row.Cells["MemberId"].Value.ToString());
            int bookId = int.Parse(row.Cells["BookId"].Value.ToString());

            SelectMember(memberId);
            SelectBook(bookId);
        }

        protected override void OnSave()
        {
            MemberComboItem member = cmbMember.SelectedItem as MemberComboItem;
            BookComboItem book = cmbBook.SelectedItem as BookComboItem;

            if (member == null)
            {
                ToastService.Warning("Please select a member.");
                return;
            }

            if (book == null)
            {
                ToastService.Warning("Please select a book.");
                return;
            }

            ValidationResult result = _reservationService.CreateReservation(
                member.MemberId,
                book.BookId
            );

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Reservation created successfully.");
            ClearInputs();
            LoadReservations();
        }

        protected override void OnUpdate()
        {
            if (selectedReservationId <= 0)
            {
                ToastService.Warning("Please select a reservation first.");
                return;
            }

            ValidationResult result = _reservationService.ConfirmReservation(selectedReservationId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Reservation confirmed successfully.");
            ClearInputs();
            LoadReservations();
        }

        protected override void OnDelete()
        {
            if (selectedReservationId <= 0)
            {
                ToastService.Warning("Please select a reservation first.");
                return;
            }

            if (!ToastService.Confirm("Are you sure you want to cancel this reservation?"))
                return;

            ValidationResult result = _reservationService.CancelReservation(selectedReservationId);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Reservation cancelled successfully.");
            ClearInputs();
            LoadReservations();
        }

        protected override void OnSearch(string searchText)
        {
            string keyword = searchText.Trim().ToLower();

            Grid.Rows.Clear();

            foreach (var item in _reservationService.GetReservationItems())
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    item.MemberName.ToLower().Contains(keyword) ||
                    item.BookTitle.ToLower().Contains(keyword) ||
                    item.Status.ToLower().Contains(keyword))
                {
                    Grid.Rows.Add(
                        item.ReservationId,
                        item.MemberId,
                        item.MemberName,
                        item.BookId,
                        item.BookTitle,
                        item.ReservedAt.ToShortDateString(),
                        item.ExpiresAt.ToShortDateString(),
                        item.Status
                    );
                }
            }

            RefreshEmptyState();
        }

        protected override void ClearInputs()
        {
            selectedReservationId = 0;

            if (cmbMember.Items.Count > 0)
                cmbMember.SelectedIndex = 0;

            if (cmbBook.Items.Count > 0)
                cmbBook.SelectedIndex = 0;

            Grid.ClearSelection();
        }

        private void SelectMember(int memberId)
        {
            for (int i = 0; i < cmbMember.Items.Count; i++)
            {
                MemberComboItem item = cmbMember.Items[i] as MemberComboItem;

                if (item != null && item.MemberId == memberId)
                {
                    cmbMember.SelectedIndex = i;
                    return;
                }
            }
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