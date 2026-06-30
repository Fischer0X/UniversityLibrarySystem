using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UniversityLibrarySystem.UI
{
    public class ModernButton : Button
    {
        private bool _isHovered;
        private float _hoverProgress;
        private float _iconAngle;

        private readonly Timer _animationTimer;

        public bool IsActive { get; set; }

        public string IconText { get; set; } = string.Empty;

        public Image IconImage { get; set; }

        public bool RotateIconOnHover { get; set; } = true;

        public int IconSize { get; set; } = 22;

        public int BorderRadius { get; set; } = 12;

        public int BorderSize { get; set; } = 0;

        public Color BorderColor { get; set; } = Color.Transparent;

        public Color NormalBackColor { get; set; } = Theme.Primary;

        public Color HoverBackColor { get; set; } = Theme.PrimaryLight;

        public Color ActiveBackColor { get; set; } = Theme.Secondary;

        public Color NormalForeColor { get; set; } = Theme.LightText;

        public Color HoverForeColor { get; set; } = Color.White;

        public Color ActiveForeColor { get; set; } = Color.White;

        public bool ShowActiveIndicator { get; set; } = false;

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            Height = 44;
            Cursor = Cursors.Hand;

            Font = Theme.MenuFont;
            TextAlign = ContentAlignment.MiddleLeft;
            Padding = new Padding(14, 0, 0, 0);

            BackColor = NormalBackColor;
            ForeColor = NormalForeColor;

            DoubleBuffered = true;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            _animationTimer = new Timer
            {
                Interval = 15
            };
            _animationTimer.Tick += AnimationTimer_Tick;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            _animationTimer.Start();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (_isHovered)
            {
                if (_hoverProgress < 1f)
                    _hoverProgress += 0.08f;

                if (_hoverProgress > 1f)
                    _hoverProgress = 1f;

                if (RotateIconOnHover && IconImage != null)
                {
                    _iconAngle += 12f;

                    if (_iconAngle >= 360f)
                        _iconAngle = 0f;
                }
            }
            else
            {
                if (_hoverProgress > 0f)
                    _hoverProgress -= 0.08f;

                if (_hoverProgress < 0f)
                    _hoverProgress = 0f;

                if (_iconAngle > 0f)
                {
                    _iconAngle -= 18f;

                    if (_iconAngle < 0f)
                        _iconAngle = 0f;
                }

                if (_hoverProgress <= 0f && _iconAngle <= 0f)
                    _animationTimer.Stop();
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            pevent.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            Color backgroundColor = GetCurrentBackColor();
            Color foregroundColor = GetCurrentForeColor();

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = GetRoundedPath(rect, BorderRadius))
            using (SolidBrush backgroundBrush = new SolidBrush(backgroundColor))
            {
                pevent.Graphics.FillPath(backgroundBrush, path);

                if (BorderSize > 0)
                {
                    using (Pen borderPen = new Pen(BorderColor, BorderSize))
                    {
                        pevent.Graphics.DrawPath(borderPen, path);
                    }
                }
            }

            if (IsActive && ShowActiveIndicator)
            {
                Rectangle indicator = new Rectangle(0, 9, 4, Height - 18);

                using (GraphicsPath indicatorPath = GetRoundedPath(indicator, 3))
                using (SolidBrush indicatorBrush = new SolidBrush(Color.White))
                {
                    pevent.Graphics.FillPath(indicatorBrush, indicatorPath);
                }
            }

            int textStartX = 18;

            if (IconImage != null)
            {
                int iconX = 18;
                int iconY = (Height - IconSize) / 2;

                DrawRotatingIcon(
                    pevent.Graphics,
                    IconImage,
                    new Rectangle(iconX, iconY, IconSize, IconSize),
                    _iconAngle
                );

                textStartX = iconX + IconSize + 14;
            }
            else if (!string.IsNullOrWhiteSpace(IconText))
            {
                using (SolidBrush iconBrush = new SolidBrush(foregroundColor))
                {
                    pevent.Graphics.DrawString(
                        IconText,
                        new Font("Segoe UI", 11, FontStyle.Regular),
                        iconBrush,
                        new RectangleF(18, 0, 28, Height),
                        new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        }
                    );
                }

                textStartX = 58;
            }

            using (SolidBrush textBrush = new SolidBrush(foregroundColor))
            {
                StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter
                };

                Rectangle textRect = new Rectangle(
                    textStartX,
                    0,
                    Width - textStartX - 12,
                    Height
                );

                pevent.Graphics.DrawString(
                    Text,
                    Font,
                    textBrush,
                    textRect,
                    format
                );
            }
        }

        private void DrawRotatingIcon(Graphics graphics, Image image, Rectangle rect, float angle)
        {
            float centerX = rect.X + rect.Width / 2f;
            float centerY = rect.Y + rect.Height / 2f;

            GraphicsState state = graphics.Save();

            graphics.TranslateTransform(centerX, centerY);
            graphics.RotateTransform(angle);
            graphics.TranslateTransform(-centerX, -centerY);

            graphics.DrawImage(image, rect);

            graphics.Restore(state);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Width <= 0 || Height <= 0)
                return;

            int radius = Math.Min(BorderRadius, Math.Min(Width, Height) / 2);

            using (GraphicsPath path = GetRoundedPath(
                new Rectangle(0, 0, Width, Height),
                radius))
            {
                Region = new Region(path);
            }
        }

        private Color GetCurrentBackColor()
        {
            if (IsActive)
                return ActiveBackColor;

            return Blend(NormalBackColor, HoverBackColor, _hoverProgress);
        }

        private Color GetCurrentForeColor()
        {
            if (IsActive)
                return ActiveForeColor;

            return Blend(NormalForeColor, HoverForeColor, _hoverProgress);
        }

        private Color Blend(Color from, Color to, float amount)
        {
            if (amount < 0f)
                amount = 0f;

            if (amount > 1f)
                amount = 1f;

            int r = (int)(from.R + (to.R - from.R) * amount);
            int g = (int)(from.G + (to.G - from.G) * amount);
            int b = (int)(from.B + (to.B - from.B) * amount);

            return Color.FromArgb(r, g, b);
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