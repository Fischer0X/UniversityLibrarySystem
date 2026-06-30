using System.Drawing;
using System.Windows.Forms;

namespace UniversityLibrarySystem.UI
{
    public static class UiFactory
    {
        public static Label Title(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = Theme.TitleFont,
                ForeColor = Theme.Text
            };
        }

        public static Label Label(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = Theme.SmallFont,
                ForeColor = Theme.MutedText
            };
        }

        public static ModernTextBox TextBox(string placeholder = "")
        {
            return new ModernTextBox
            {
                Placeholder = placeholder,
                Height = 42,
                BorderRadius = 12,
                BorderColor = Theme.Border,
                FocusBorderColor = Theme.Secondary
            };
        }

        public static ComboBox ComboBox()
        {
            return new ComboBox
            {
                Font = Theme.NormalFont,
                Height = 38,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Theme.Text,
                FlatStyle = FlatStyle.Flat
            };
        }

        public static ModernButton PrimaryButton(string text)
        {
            return new ModernButton
            {
                Text = text,
                Height = 42,
                NormalBackColor = Theme.Secondary,
                HoverBackColor = Theme.SecondaryDark,
                ActiveBackColor = Color.FromArgb(30, 64, 175),
                NormalForeColor = Color.White,
                HoverForeColor = Color.White,
                ActiveForeColor = Color.White,
                BorderSize = 0,
                BorderRadius = 12,
                Font = Theme.MediumFont
            };
        }

        public static ModernButton SecondaryButton(string text)
        {
            return new ModernButton
            {
                Text = text,
                Height = 42,
                NormalBackColor = Color.White,
                HoverBackColor = Color.FromArgb(241, 245, 249),
                ActiveBackColor = Theme.SecondaryLight,
                NormalForeColor = Theme.Text,
                HoverForeColor = Theme.Primary,
                ActiveForeColor = Theme.Primary,
                BorderSize = 1,
                BorderColor = Theme.Border,
                BorderRadius = 12,
                Font = Theme.MediumFont
            };
        }

        public static ModernButton DangerButton(string text)
        {
            return new ModernButton
            {
                Text = text,
                Height = 42,
                NormalBackColor = Theme.DangerLight,
                HoverBackColor = Color.FromArgb(254, 202, 202),
                ActiveBackColor = Theme.Danger,
                NormalForeColor = Theme.Danger,
                HoverForeColor = Theme.Danger,
                ActiveForeColor = Color.White,
                BorderSize = 1,
                BorderColor = Color.FromArgb(252, 165, 165),
                BorderRadius = 12,
                Font = Theme.MediumFont
            };
        }

        public static RoundedPanel Card()
        {
            return new RoundedPanel
            {
                BackColor = Theme.Card,
                BorderColor = Theme.SoftBorder,
                BorderRadius = 22,
                BorderSize = 1,
                Padding = new Padding(22),
                Margin = new Padding(10)
            };
        }

        public static DataGridView Grid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                MultiSelect = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            };

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersHeight = 46;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.MediumFont;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.DefaultCellStyle.Font = Theme.NormalFont;
            grid.DefaultCellStyle.ForeColor = Theme.Text;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Theme.SecondaryLight;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            grid.RowTemplate.Height = 42;
            grid.GridColor = Theme.SoftBorder;

            return grid;
        }
    }
}