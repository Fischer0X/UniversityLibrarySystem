using System;
using System.Drawing;
using System.Windows.Forms;
using UniversityLibrarySystem.Security;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;

namespace UniversityLibrarySystem.Forms
{
    public class LoginForm : Form
    {
        private readonly IAuthService _authService = new MockAuthService();

        private ModernTextBox txtUsername = null;
        private ModernTextBox txtPassword = null;
        private Label lblError = null;
        private ModernButton btnLogin = null;

        private Panel rightPanel = null;
        private RoundedPanel loginCard = null;

        public LoginForm()
        {
            Text = "Login - University Library System";
            StartPosition = FormStartPosition.CenterScreen;

            Size = new Size(1100, 680);
            MinimumSize = new Size(1000, 620);

            BackColor = Theme.Background;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            BuildUi();
        }

        private void BuildUi()
        {
            TableLayoutPanel container = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Theme.Background
            };

            container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));

            Panel leftPanel = BuildLeftPanel();

            rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Padding = new Padding(30)
            };

            loginCard = BuildLoginCard();

            rightPanel.Controls.Add(loginCard);

            rightPanel.Resize += delegate
            {
                CenterLoginCard();
            };

            container.Controls.Add(leftPanel, 0, 0);
            container.Controls.Add(rightPanel, 1, 0);

            Controls.Add(container);

            Shown += delegate
            {
                CenterLoginCard();
                txtUsername.Focus();
            };
        }

        private Panel BuildLeftPanel()
        {
            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Primary,
                Padding = new Padding(50)
            };

            Label appTitle = new Label
            {
                Text = "University Library\nManagement System",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(55, 115)
            };

            Label appSubtitle = new Label
            {
                Text = "Manage books, members, loans, reservations and reports professionally.",
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = false,
                Width = 390,
                Height = 90,
                Location = new Point(60, 265)
            };

            Label feature1 = new Label
            {
                Text = "✓ Secure role-based access",
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(60, 380)
            };

            Label feature2 = new Label
            {
                Text = "✓ Manage books, copies and members",
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(60, 415)
            };

            Label feature3 = new Label
            {
                Text = "✓ Track loans, reservations and fines",
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(60, 450)
            };

            leftPanel.Controls.Add(appTitle);
            leftPanel.Controls.Add(appSubtitle);
            leftPanel.Controls.Add(feature1);
            leftPanel.Controls.Add(feature2);
            leftPanel.Controls.Add(feature3);

            return leftPanel;
        }

        private RoundedPanel BuildLoginCard()
        {
            RoundedPanel card = new RoundedPanel
            {
                Width = 390,
                Height = 430,
                BackColor = Color.White,
                BorderRadius = 22,
                BorderColor = Theme.Border,
                BorderSize = 1,
                Padding = new Padding(28)
            };

            Label title = new Label
            {
                Text = "Welcome Back",
                Font = Theme.TitleFont,
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(30, 28)
            };

            Label subtitle = new Label
            {
                Text = "Login to continue to your dashboard",
                Font = Theme.SmallFont,
                ForeColor = Theme.MutedText,
                AutoSize = true,
                Location = new Point(32, 70)
            };

            Label lblUsername = UiFactory.Label("Username");
            lblUsername.Location = new Point(32, 120);

            txtUsername = UiFactory.TextBox("admin / librarian / member");
            txtUsername.Location = new Point(32, 146);
            txtUsername.Width = 325;

            Label lblPassword = UiFactory.Label("Password");
            lblPassword.Location = new Point(32, 205);

            txtPassword = UiFactory.TextBox("Password");
            txtPassword.Location = new Point(32, 231);
            txtPassword.Width = 325;
            txtPassword.UseSystemPasswordChar = true;

            lblError = new Label
            {
                Text = string.Empty,
                ForeColor = Theme.Danger,
                Font = Theme.SmallFont,
                AutoSize = false,
                Width = 325,
                Height = 40,
                Location = new Point(32, 280)
            };

            btnLogin = UiFactory.PrimaryButton("Login");
            btnLogin.IconText = "🔐";
            btnLogin.Location = new Point(32, 335);
            btnLogin.Width = 325;
            btnLogin.Height = 44;
            btnLogin.Click += BtnLogin_Click;

            Label demoInfo = new Label
            {
                Text = "Demo: admin / Admin@123",
                ForeColor = Theme.MutedText,
                Font = Theme.SmallFont,
                AutoSize = true,
                Location = new Point(32, 390)
            };

            card.Controls.Add(title);
            card.Controls.Add(subtitle);
            card.Controls.Add(lblUsername);
            card.Controls.Add(txtUsername);
            card.Controls.Add(lblPassword);
            card.Controls.Add(txtPassword);
            card.Controls.Add(lblError);
            card.Controls.Add(btnLogin);
            card.Controls.Add(demoInfo);

            return card;
        }

        private void CenterLoginCard()
        {
            if (rightPanel == null || loginCard == null)
                return;

            int x = (rightPanel.ClientSize.Width - loginCard.Width) / 2;
            int y = (rightPanel.ClientSize.Height - loginCard.Height) / 2;

            if (x < 20)
                x = 20;

            if (y < 20)
                y = 20;

            loginCard.Location = new Point(x, y);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            string username = txtUsername.TextValue.Trim();
            string password = txtPassword.TextValue;

            if (_authService.Login(username, password, out UserRole role, out string error))
            {
                AppSession.Start(1, username, role);

                Hide();

                MainForm mainForm = new MainForm();

                mainForm.FormClosed += delegate
                {
                    AppSession.End();
                    Close();
                };

                mainForm.Show();
            }
            else
            {
                lblError.Text = error;
            }
        }
    }
}