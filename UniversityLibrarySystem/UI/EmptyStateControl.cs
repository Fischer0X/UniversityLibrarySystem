using System.Drawing;
using System.Windows.Forms;

namespace UniversityLibrarySystem.UI
{
    public class EmptyStateControl : UserControl
    {
        private readonly Label _icon;
        private readonly Label _title;
        private readonly Label _description;

        public EmptyStateControl()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;

            _icon = new Label
            {
                Text = "📭",
                Font = new Font("Segoe UI Emoji", 38),
                AutoSize = false,
                Height = 70,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.BottomCenter
            };

            _title = new Label
            {
                Text = "No data available",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Theme.Text,
                AutoSize = false,
                Height = 34,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _description = new Label
            {
                Text = "Records will appear here after you add or load data.",
                Font = Theme.SmallFont,
                ForeColor = Theme.MutedText,
                AutoSize = false,
                Height = 40,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.TopCenter
            };

            Controls.Add(_description);
            Controls.Add(_title);
            Controls.Add(_icon);
        }

        public void SetText(string title, string description)
        {
            _title.Text = title;
            _description.Text = description;
        }
    }
}