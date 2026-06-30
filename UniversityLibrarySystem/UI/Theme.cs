using System.Drawing;

namespace UniversityLibrarySystem.UI
{
    public static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(15, 23, 42);
        public static readonly Color PrimaryLight = Color.FromArgb(30, 41, 59);
        public static readonly Color PrimarySoft = Color.FromArgb(51, 65, 85);

        public static readonly Color Secondary = Color.FromArgb(37, 99, 235);
        public static readonly Color SecondaryDark = Color.FromArgb(29, 78, 216);
        public static readonly Color SecondaryLight = Color.FromArgb(219, 234, 254);

        public static readonly Color Background = Color.FromArgb(241, 245, 249);
        public static readonly Color Card = Color.White;
        public static readonly Color Border = Color.FromArgb(203, 213, 225);
        public static readonly Color SoftBorder = Color.FromArgb(226, 232, 240);

        public static readonly Color Text = Color.FromArgb(15, 23, 42);
        public static readonly Color MutedText = Color.FromArgb(100, 116, 139);
        public static readonly Color LightText = Color.FromArgb(226, 232, 240);

        public static readonly Color InputBack = Color.White;
        public static readonly Color InputFocusBorder = Color.FromArgb(37, 99, 235);

        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color SuccessLight = Color.FromArgb(220, 252, 231);

        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color WarningLight = Color.FromArgb(254, 243, 199);

        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerLight = Color.FromArgb(254, 226, 226);

        public static readonly Font TitleFont = new Font("Segoe UI Semibold", 20, FontStyle.Bold);
        public static readonly Font PageTitleFont = new Font("Segoe UI Semibold", 17, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Segoe UI Semibold", 13, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static readonly Font MediumFont = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 9, FontStyle.Regular);
        public static readonly Font TinyFont = new Font("Segoe UI", 8, FontStyle.Regular);
        public static readonly Font MenuFont = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
    }
}