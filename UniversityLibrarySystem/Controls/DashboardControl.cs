using System.Drawing;
using System.Windows.Forms;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;

namespace UniversityLibrarySystem.Controls
{
    public class DashboardControl : BasePageControl, IRefreshable
    {
        private readonly DashboardService _dashboardService = new DashboardService();

        private Label lblTotalBooks;
        private Label lblAvailableCopies;
        private Label lblActiveLoans;
        private Label lblOverdueLoans;

        private DataGridView recentLoansGrid;
        private DataGridView overdueLoansGrid;

        public DashboardControl()
        {
            SetHeader("Dashboard", "Overview of library activity, circulation status and quick insights.");

            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            TableLayoutPanel statsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 190,
                ColumnCount = 4,
                RowCount = 1
            };

            for (int i = 0; i < 4; i++)
            {
                statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            }

            statsGrid.Controls.Add(
                CreateStatCard("books.png", "Total Books", out lblTotalBooks, "Books registered in catalog", Theme.Secondary),
                0,
                0
            );

            statsGrid.Controls.Add(
                CreateStatCard("copies.png", "Available Copies", out lblAvailableCopies, "Ready for borrowing", Theme.Success),
                1,
                0
            );

            statsGrid.Controls.Add(
                CreateStatCard("issue-loan.png", "Active Loans", out lblActiveLoans, "Currently borrowed", Theme.Warning),
                2,
                0
            );

            statsGrid.Controls.Add(
                CreateStatCard("fines.png", "Overdue Loans", out lblOverdueLoans, "Need follow-up", Theme.Danger),
                3,
                0
            );

            TableLayoutPanel bottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 22, 0, 0)
            };

            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            bottom.Controls.Add(CreateRecentLoansCard(), 0, 0);
            bottom.Controls.Add(CreateOverdueLoansCard(), 1, 0);

            BodyPanel.Controls.Add(bottom);
            BodyPanel.Controls.Add(statsGrid);
        }

        private Panel CreateStatCard(string iconName, string title, out Label valueLabel, string description, Color color)
        {
            RoundedPanel card = UiFactory.Card();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(10);

            PictureBox icon = new PictureBox
            {
                Image = IconProvider.Load(iconName),
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 54,
                Height = 54,
                Location = new Point(22, 34)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = Theme.MediumFont,
                ForeColor = Theme.MutedText,
                AutoSize = true,
                Location = new Point(92, 28)
            };

            valueLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI Semibold", 26, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(90, 52)
            };

            Label lblDescription = new Label
            {
                Text = description,
                Font = Theme.SmallFont,
                ForeColor = Theme.MutedText,
                AutoSize = true,
                Location = new Point(94, 104)
            };

            card.Controls.Add(icon);
            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);
            card.Controls.Add(lblDescription);

            return card;
        }

        private Panel CreateRecentLoansCard()
        {
            RoundedPanel card = UiFactory.Card();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(10);

            Label lblTitle = new Label
            {
                Text = "Recent Loans",
                Font = Theme.HeaderFont,
                ForeColor = Theme.Text,
                Dock = DockStyle.Top,
                Height = 28
            };

            Label lblSubtitle = new Label
            {
                Text = "Latest borrowing operations",
                Font = Theme.SmallFont,
                ForeColor = Theme.MutedText,
                Dock = DockStyle.Top,
                Height = 26
            };

            recentLoansGrid = UiFactory.Grid();
            recentLoansGrid.Columns.Add("Book", "Book");
            recentLoansGrid.Columns.Add("Member", "Member");
            recentLoansGrid.Columns.Add("Date", "Issue Date");
            recentLoansGrid.Columns.Add("Status", "Status");

            card.Controls.Add(recentLoansGrid);
            card.Controls.Add(lblSubtitle);
            card.Controls.Add(lblTitle);

            return card;
        }

        private Panel CreateOverdueLoansCard()
        {
            RoundedPanel card = UiFactory.Card();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(10);

            Label lblTitle = new Label
            {
                Text = "Overdue Alerts",
                Font = Theme.HeaderFont,
                ForeColor = Theme.Text,
                Dock = DockStyle.Top,
                Height = 28
            };

            Label lblSubtitle = new Label
            {
                Text = "Loans requiring attention",
                Font = Theme.SmallFont,
                ForeColor = Theme.MutedText,
                Dock = DockStyle.Top,
                Height = 26
            };

            overdueLoansGrid = UiFactory.Grid();
            overdueLoansGrid.Columns.Add("Book", "Book");
            overdueLoansGrid.Columns.Add("Member", "Member");
            overdueLoansGrid.Columns.Add("DueDate", "Due Date");
            overdueLoansGrid.Columns.Add("Fine", "Estimated Fine");

            card.Controls.Add(overdueLoansGrid);
            card.Controls.Add(lblSubtitle);
            card.Controls.Add(lblTitle);

            return card;
        }

        public void RefreshData()
        {
            lblTotalBooks.Text = _dashboardService.GetTotalBooks().ToString();
            lblAvailableCopies.Text = _dashboardService.GetAvailableCopies().ToString();
            lblActiveLoans.Text = _dashboardService.GetActiveLoans().ToString();
            lblOverdueLoans.Text = _dashboardService.GetOverdueLoans().ToString();

            LoadRecentLoans();
            LoadOverdueLoans();
        }

        private void LoadRecentLoans()
        {
            recentLoansGrid.Rows.Clear();

            foreach (var loan in _dashboardService.GetRecentLoans())
            {
                recentLoansGrid.Rows.Add(
                    loan.BookTitle,
                    loan.MemberName,
                    loan.IssueDate.ToShortDateString(),
                    loan.Status
                );
            }
        }

        private void LoadOverdueLoans()
        {
            overdueLoansGrid.Rows.Clear();

            foreach (var loan in _dashboardService.GetOverdueLoanItems())
            {
                overdueLoansGrid.Rows.Add(
                    loan.BookTitle,
                    loan.MemberName,
                    loan.DueDate.ToShortDateString(),
                    loan.EstimatedFine.ToString("0.00")
                );
            }
        }
    }
}