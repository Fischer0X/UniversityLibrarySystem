using System.Drawing;
using System.Windows.Forms;

namespace UniversityLibrarySystem.UI
{
    public class SearchBoxControl : UserControl
    {
        private readonly PictureBox _iconBox;
        private readonly ModernTextBox _textBox;
        private readonly Button _clearButton;

        public string SearchText
        {
            get
            {
                return _textBox.TextValue;
            }
            set
            {
                _textBox.TextValue = value;
            }
        }

        public SearchBoxControl()
        {
            Height = 44;
            Width = 340;
            BackColor = Color.Transparent;
            Padding = new Padding(0);

            _iconBox = new PictureBox
            {
                Image = IconProvider.Load("search.png"),
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 22,
                Height = 22,
                Left = 12,
                Top = 11
            };

            _textBox = new ModernTextBox
            {
                Placeholder = "Search records...",
                Left = 44,
                Top = 0,
                Width = 245,
                Height = 44,
                BorderRadius = 12
            };

            _clearButton = new Button
            {
                Text = "×",
                Width = 32,
                Height = 32,
                Left = 298,
                Top = 6,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Theme.MutedText,
                Font = new Font("Segoe UI Semibold", 13, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            _clearButton.FlatAppearance.BorderSize = 0;

            _clearButton.Click += delegate
            {
                _textBox.TextValue = string.Empty;
                _textBox.FocusInput();
            };

            Controls.Add(_iconBox);
            Controls.Add(_textBox);
            Controls.Add(_clearButton);

            Resize += delegate
            {
                LayoutControls();
            };

            LayoutControls();
        }

        private void LayoutControls()
        {
            _iconBox.Left = 12;
            _iconBox.Top = (Height - _iconBox.Height) / 2;

            _clearButton.Left = Width - _clearButton.Width - 8;
            _clearButton.Top = (Height - _clearButton.Height) / 2;

            _textBox.Left = 42;
            _textBox.Top = 0;
            _textBox.Width = Width - 84;
            _textBox.Height = Height;
        }
    }
}