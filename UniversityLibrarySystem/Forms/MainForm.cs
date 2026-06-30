using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UniversityLibrarySystem.Controls;
using UniversityLibrarySystem.Security;
using UniversityLibrarySystem.UI;

namespace UniversityLibrarySystem.Forms
{
    public class MainForm : Form
    {
        private Panel sidebarPanel;
        private Panel topBarPanel;
        private Panel contentPanel;
        private Panel menuPanel;

        private Label lblPageTitle;
        private Label lblCurrentUser;
        private SearchBoxControl globalSearch;

        private ModernButton dashboardButton;
        private ModernButton currentActiveButton;

        private readonly List<ModernButton> menuButtons = new List<ModernButton>();
        private readonly Dictionary<string, UserControl> pageCache = new Dictionary<string, UserControl>();

        public MainForm()
        {
            Text = "University Library Management System";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1250, 780);
            BackColor = Theme.Background;

            BuildLayout();

            NavigateTo("Dashboard", dashboardButton, CreateDashboardPage);
        }

        private void BuildLayout()
        {
            SuspendLayout();

            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 300,
                BackColor = Theme.Primary,
                Padding = new Padding(18)
            };

            topBarPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Color.White,
                Padding = new Padding(28, 14, 28, 14)
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background
            };

            BuildSidebar();
            BuildTopBar();

            Controls.Add(contentPanel);
            Controls.Add(topBarPanel);
            Controls.Add(sidebarPanel);

            ResumeLayout(true);
        }

        private void BuildSidebar()
        {
            Panel logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 98,
                BackColor = Theme.Primary
            };

            PictureBox logoIcon = new PictureBox
            {
                Image = IconProvider.Load("app-logo.png", "dashboard.png"),
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 42,
                Height = 42,
                Location = new Point(10, 18)
            };

            Label logoText = new Label
            {
                Text = "ULMS",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 23, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(60, 15)
            };

            Label subtitle = new Label
            {
                Text = "University Library System",
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = Theme.SmallFont,
                AutoSize = true,
                Location = new Point(63, 56)
            };

            logoPanel.Controls.Add(logoIcon);
            logoPanel.Controls.Add(logoText);
            logoPanel.Controls.Add(subtitle);

            Panel userPanel = BuildUserPanel();

            menuPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Primary,
                AutoScroll = true,
                Padding = new Padding(0, 8, 0, 8)
            };

            sidebarPanel.Controls.Add(menuPanel);
            sidebarPanel.Controls.Add(userPanel);
            sidebarPanel.Controls.Add(logoPanel);

            int top = 10;

            AddSectionLabel("MAIN", ref top);

            dashboardButton = AddMenuButton("Dashboard", "dashboard.png", ref top, delegate
            {
                NavigateTo("Dashboard", dashboardButton, CreateDashboardPage);
            });

            AddSectionLabel("CATALOG", ref top);

            AddMenuButton("Books", "books.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Books", btn, CreateBookPage);
            });

            AddMenuButton("Book Copies", "copies.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Book Copies", btn, CreateBookCopyPage);
            });

            AddMenuButton("Authors", "authors.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Authors", btn, CreateAuthorPage);
            });

            AddMenuButton("Book Categories", "categories.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Books Categories", btn, CreateCategoryPage);
            });

            AddSectionLabel("OPERATIONS", ref top);

            AddMenuButton("Members", "members.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Members", btn, CreateMemberPage);
            });

            AddMenuButton("Issue Loan", "issue-loan.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Issue Loan", btn, CreateLoanPage);
            });

            AddMenuButton("Return Book", "return-book.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Return Book", btn, CreateReturnPage);
            });

            AddMenuButton("Reservations", "reservations.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Reservations", btn, CreateReservationPage);
            });

            AddMenuButton("Fines", "fines.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Fines", btn, CreateFinePage);
            });

            AddSectionLabel("INSIGHTS", ref top);

            AddMenuButton("Reports", "reports.png", ref top, delegate (ModernButton btn)
            {
                NavigateTo("Reports", btn, CreateReportsPage);
            });

            if (AppSession.IsAdmin())
            {
                AddSectionLabel("ADMINISTRATION", ref top);

                AddMenuButton("Users", "users.png", ref top, delegate (ModernButton btn)
                {
                    NavigateTo("Users & Roles", btn, CreateUsersPage);
                });

                AddMenuButton("Settings", "settings.png", ref top, delegate (ModernButton btn)
                {
                    NavigateTo("Settings", btn, CreateSettingsPage);
                });

                AddMenuButton("Backup", "backup.png", ref top, delegate (ModernButton btn)
                {
                    NavigateTo("Backup & Restore", btn, CreateBackupPage);
                });
            }
        }

        private Panel BuildUserPanel()
        {
            Panel wrapper = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 104,
                BackColor = Theme.Primary,
                Padding = new Padding(0, 10, 0, 0)
            };

            RoundedPanel card = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.PrimaryLight,
                BorderColor = Theme.PrimarySoft,
                BorderRadius = 18,
                BorderSize = 1,
                Padding = new Padding(14)
            };

            PictureBox avatar = new PictureBox
            {
                Image = IconProvider.Load("user-avatar.png"),
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 42,
                Height = 42,
                Location = new Point(12, 20)
            };

            Label username = new Label
            {
                Text = string.IsNullOrWhiteSpace(AppSession.Username)
                    ? "Unknown User"
                    : AppSession.Username,
                ForeColor = Color.White,
                Font = Theme.MediumFont,
                AutoSize = false,
                Width = 150,
                Height = 24,
                Location = new Point(64, 20),
                AutoEllipsis = true
            };

            Label role = new Label
            {
                Text = AppSession.Role.ToString(),
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = Theme.TinyFont,
                AutoSize = false,
                Width = 150,
                Height = 22,
                Location = new Point(66, 45),
                AutoEllipsis = true
            };

            card.Controls.Add(avatar);
            card.Controls.Add(username);
            card.Controls.Add(role);

            wrapper.Controls.Add(card);

            return wrapper;
        }

        private void AddSectionLabel(string text, ref int top)
        {
            Label label = new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI Semibold", 8, FontStyle.Bold),
                AutoSize = false,
                Width = 230,
                Height = 24,
                Left = 14,
                Top = top,
                TextAlign = ContentAlignment.MiddleLeft
            };

            menuPanel.Controls.Add(label);

            top += 30;
        }

        private ModernButton AddMenuButton(string text, string iconFileName, ref int top, Action<ModernButton> action)
        {
            ModernButton button = new ModernButton
            {
                Text = text,
                IconImage = IconProvider.Load(iconFileName),

                Width = 260,
                Height = 48,
                Left = 4,
                Top = top,

                NormalBackColor = Theme.Primary,
                HoverBackColor = Theme.PrimaryLight,
                ActiveBackColor = Theme.Secondary,

                NormalForeColor = Color.FromArgb(226, 232, 240),
                HoverForeColor = Color.White,
                ActiveForeColor = Color.White,

                BorderSize = 0,
                BorderRadius = 14,

                ShowActiveIndicator = true,
                RotateIconOnHover = false,
                IconSize = 20,

                Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold)
            };

            button.Click += delegate
            {
                action(button);
            };

            menuButtons.Add(button);
            menuPanel.Controls.Add(button);

            top += 54;

            return button;
        }



        private void BuildTopBar()
        {
            lblPageTitle = new Label
            {
                Text = "Dashboard",
                AutoSize = false,
                Font = Theme.PageTitleFont,
                ForeColor = Theme.Text,
                Location = new Point(28, 24),
                Size = new Size(420, 34),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            globalSearch = new SearchBoxControl
            {
                Width = 340,
                Height = 44,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            lblCurrentUser = new Label
            {
                Text = AppSession.Username + " (" + AppSession.Role + ")",
                AutoSize = false,
                Width = 220,
                Height = 26,
                Font = Theme.SmallFont,
                ForeColor = Theme.MutedText,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true
            };

            ModernButton btnLogout = UiFactory.DangerButton("Logout");
            btnLogout.IconImage = IconProvider.Load("logout.png");
            btnLogout.RotateIconOnHover = false;
            btnLogout.IconSize = 22;
            btnLogout.Width = 120;
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnLogout.Click += delegate
            {
                if (ToastService.Confirm("Do you want to logout?"))
                {
                    AppSession.End();
                    Close();
                }
            };

            topBarPanel.Controls.Add(lblPageTitle);
            topBarPanel.Controls.Add(globalSearch);
            topBarPanel.Controls.Add(lblCurrentUser);
            topBarPanel.Controls.Add(btnLogout);

            topBarPanel.Resize += delegate
            {
                LayoutTopBar(btnLogout);
            };

            LayoutTopBar(btnLogout);
        }

        private void LayoutTopBar(ModernButton btnLogout)
        {
            if (btnLogout == null)
                return;

            btnLogout.Left = topBarPanel.Width - 150;
            btnLogout.Top = 20;

            lblCurrentUser.Left = btnLogout.Left - 240;
            lblCurrentUser.Top = 29;

            globalSearch.Left = lblCurrentUser.Left - 370;
            globalSearch.Top = 19;

            int titleWidth = globalSearch.Left - 60;

            if (titleWidth < 250)
                titleWidth = 250;

            lblPageTitle.Width = titleWidth;
        }

        private void NavigateTo(string title, ModernButton activeButton, System.Func<UserControl> pageFactory)
        {
            if (string.IsNullOrWhiteSpace(title) || pageFactory == null)
                return;

            lblPageTitle.Text = title;

            SetActiveMenu(activeButton);

            UserControl page;

            if (pageCache.ContainsKey(title))
            {
                page = pageCache[title];
            }
            else
            {
                page = pageFactory();
                page.Dock = DockStyle.Fill;
                pageCache.Add(title, page);
            }

            IRefreshable refreshable = page as IRefreshable;

            if (refreshable != null)
            {
                refreshable.RefreshData();
            }

            PageTransitionManager.SwitchTo(contentPanel, page);
        }

        private void SetActiveMenu(ModernButton activeButton)
        {
            if (currentActiveButton == activeButton)
                return;

            foreach (ModernButton button in menuButtons)
            {
                button.IsActive = false;
                button.Invalidate();
            }

            currentActiveButton = activeButton;

            if (currentActiveButton != null)
            {
                currentActiveButton.IsActive = true;
                currentActiveButton.Invalidate();
            }
        }

        private UserControl CreateDashboardPage()
        {
            return new DashboardControl();
        }

        private UserControl CreateBookPage()
        {
            return new BookControl();
        }

        private UserControl CreateBookCopyPage()
        {
            return new BookCopyControl();
        }

        private UserControl CreateAuthorPage()
        {
            return new AuthorControl();
        }

        private UserControl CreateCategoryPage()
        {
            return new CategoryControl();
        }

        private UserControl CreateMemberPage()
        {
            return new MemberControl();
        }

        private UserControl CreateLoanPage()
        {
            return new LoanControl();
        }

        private UserControl CreateReturnPage()
        {
            return new ReturnControl();
        }

        private UserControl CreateReservationPage()
        {
            return new ReservationControl();
        }

        private UserControl CreateFinePage()
        {
            return new FineControl();
        }

        private UserControl CreateReportsPage()
        {
            return new ReportsControl();
        }

        private UserControl CreateUsersPage()
        {
            return new UserManagementControl();
        }

        private UserControl CreateSettingsPage()
        {
            return new SettingsControl();
        }

        private UserControl CreateBackupPage()
        {
            return new BackupRestoreControl();
        }
    }
}
