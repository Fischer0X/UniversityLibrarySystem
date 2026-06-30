using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UniversityLibrarySystem.UI
{
    public class ModernTextBox : UserControl
    {
        private readonly TextBox _textBox;
        private bool _isPlaceholderActive;
        private bool _isFocused;

        public string Placeholder { get; set; }

        public bool IsPassword { get; set; }

        public int BorderRadius { get; set; }

        public int BorderSize { get; set; }

        public Color BorderColor { get; set; }

        public Color FocusBorderColor { get; set; }

        public Color FillColor { get; set; }

        public string TextValue
        {
            get
            {
                if (_isPlaceholderActive)
                    return string.Empty;

                return _textBox.Text;
            }
            set
            {
                _isPlaceholderActive = false;
                _textBox.ForeColor = Theme.Text;
                _textBox.Text = value;
                _textBox.UseSystemPasswordChar = IsPassword;
                Invalidate();
            }
        }

        public bool ReadOnly
        {
            get
            {
                return _textBox.ReadOnly;
            }
            set
            {
                _textBox.ReadOnly = value;

                if (value)
                {
                    FillColor = Color.FromArgb(248, 250, 252);
                    _textBox.BackColor = FillColor;
                }
                else
                {
                    FillColor = Theme.InputBack;
                    _textBox.BackColor = FillColor;
                }

                Invalidate();
            }
        }

        public bool UseSystemPasswordChar
        {
            get
            {
                return _textBox.UseSystemPasswordChar;
            }
            set
            {
                IsPassword = value;

                if (!_isPlaceholderActive)
                {
                    _textBox.UseSystemPasswordChar = value;
                }
            }
        }

        public ModernTextBox()
        {
            Placeholder = string.Empty;
            BorderRadius = 12;
            BorderSize = 1;
            BorderColor = Theme.Border;
            FocusBorderColor = Theme.InputFocusBorder;
            FillColor = Theme.InputBack;

            Height = 42;
            BackColor = Color.Transparent;
            Padding = new Padding(14, 9, 14, 8);

            _textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Font = Theme.NormalFont,
                ForeColor = Theme.Text,
                BackColor = FillColor
            };

            Controls.Add(_textBox);

            _textBox.Enter += TextBox_Enter;
            _textBox.Leave += TextBox_Leave;
            _textBox.TextChanged += delegate
            {
                Invalidate();
            };

            DoubleBuffered = true;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            ApplyPlaceholderIfNeeded();
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            _isFocused = true;

            if (_isPlaceholderActive)
            {
                _textBox.Text = string.Empty;
                _textBox.ForeColor = Theme.Text;
                _textBox.UseSystemPasswordChar = IsPassword;
                _isPlaceholderActive = false;
            }

            Invalidate();
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            _isFocused = false;
            ApplyPlaceholderIfNeeded();
            Invalidate();
        }

        private void ApplyPlaceholderIfNeeded()
        {
            if (string.IsNullOrWhiteSpace(_textBox.Text))
            {
                _isPlaceholderActive = true;
                _textBox.UseSystemPasswordChar = false;
                _textBox.Text = Placeholder;
                _textBox.ForeColor = Theme.MutedText;
            }
        }

        public void FocusInput()
        {
            _textBox.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            Color currentBorder = _isFocused ? FocusBorderColor : BorderColor;

            using (GraphicsPath path = GetRoundedPath(rect, BorderRadius))
            using (SolidBrush brush = new SolidBrush(FillColor))
            using (Pen pen = new Pen(currentBorder, BorderSize))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            if (radius <= 0)
            {
                path.AddRectangle(rect);
                path.CloseFigure();
                return path;
            }

            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}