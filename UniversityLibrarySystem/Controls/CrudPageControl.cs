using System.Drawing;
using System.Windows.Forms;
using UniversityLibrarySystem.UI;

namespace UniversityLibrarySystem.Controls
{
    public abstract class CrudPageControl : BasePageControl
    {
        protected RoundedPanel FormCard;
        protected RoundedPanel GridCard;

        protected DataGridView Grid;
        protected EmptyStateControl EmptyState;
        protected SearchBoxControl SearchBox;

        protected FlowLayoutPanel ButtonsPanel;

        protected ModernButton BtnSave;
        protected ModernButton BtnUpdate;
        protected ModernButton BtnDelete;
        protected ModernButton BtnClear;

        private Panel gridContentPanel;

        protected void BuildCrudLayout(string title, string subtitle)
        {
            SetHeader(title, subtitle);

            TableLayoutPanel main = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };

            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));

            FormCard = UiFactory.Card();
            FormCard.Dock = DockStyle.Fill;
            FormCard.Margin = new Padding(8);

            GridCard = UiFactory.Card();
            GridCard.Dock = DockStyle.Fill;
            GridCard.Margin = new Padding(8);

            BuildGridArea();

            ButtonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 10, 0, 0)
            };

            BtnSave = UiFactory.PrimaryButton("Save");
            BtnUpdate = UiFactory.SecondaryButton("Update");
            BtnDelete = UiFactory.DangerButton("Delete");
            BtnClear = UiFactory.SecondaryButton("Clear");

            BtnSave.Width = 112;
            BtnUpdate.Width = 112;
            BtnDelete.Width = 112;
            BtnClear.Width = 112;

            BtnSave.IconImage = IconProvider.Load("save.png");
            BtnUpdate.IconImage = IconProvider.Load("update.png");
            BtnDelete.IconImage = IconProvider.Load("delete.png");
            BtnClear.IconImage = IconProvider.Load("clear.png");

            BtnSave.RotateIconOnHover = false;
            BtnUpdate.RotateIconOnHover = false;
            BtnDelete.RotateIconOnHover = false;
            BtnClear.RotateIconOnHover = false;

            BtnSave.Click += delegate { OnSave(); };
            BtnUpdate.Click += delegate { OnUpdate(); };
            BtnDelete.Click += delegate { OnDelete(); };
            BtnClear.Click += delegate { OnClear(); };

            ButtonsPanel.Controls.Add(BtnSave);
            ButtonsPanel.Controls.Add(BtnUpdate);
            ButtonsPanel.Controls.Add(BtnDelete);
            ButtonsPanel.Controls.Add(BtnClear);

            FormCard.Controls.Add(ButtonsPanel);

            main.Controls.Add(FormCard, 0, 0);
            main.Controls.Add(GridCard, 1, 0);

            BodyPanel.Controls.Add(main);
        }

        private void BuildGridArea()
        {
            Panel gridHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.White,
                Padding = new Padding(0, 8, 0, 8)
            };

            SearchBox = new SearchBoxControl
            {
                Left = 0,
                Top = 12,
                Width = 360,
                Height = 44
            };

            ModernButton btnSearch = UiFactory.PrimaryButton("Search");
            btnSearch.IconImage = IconProvider.Load("search.png");
            btnSearch.RotateIconOnHover = false;
            btnSearch.Width = 125;
            btnSearch.Left = 374;
            btnSearch.Top = 12;

            ModernButton btnReset = UiFactory.SecondaryButton("Reset");
            btnReset.IconImage = IconProvider.Load("clear.png");
            btnReset.RotateIconOnHover = false;
            btnReset.Width = 115;
            btnReset.Left = 510;
            btnReset.Top = 12;

            btnSearch.Click += delegate
            {
                OnSearch(SearchBox.SearchText);
            };

            btnReset.Click += delegate
            {
                SearchBox.SearchText = string.Empty;
                OnSearch(string.Empty);
            };

            gridHeader.Controls.Add(SearchBox);
            gridHeader.Controls.Add(btnSearch);
            gridHeader.Controls.Add(btnReset);

            gridHeader.Resize += delegate
            {
                LayoutSearchArea(gridHeader, btnSearch, btnReset);
            };

            gridContentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            Grid = UiFactory.Grid();
            Grid.Dock = DockStyle.Fill;

            EmptyState = new EmptyStateControl
            {
                Dock = DockStyle.Fill,
                Visible = false
            };

            gridContentPanel.Controls.Add(Grid);
            gridContentPanel.Controls.Add(EmptyState);

            GridCard.Controls.Add(gridContentPanel);
            GridCard.Controls.Add(gridHeader);

            LayoutSearchArea(gridHeader, btnSearch, btnReset);
        }

        private void LayoutSearchArea(Panel header, ModernButton btnSearch, ModernButton btnReset)
        {
            int width = header.Width;

            if (width <= 0)
                return;

            int resetWidth = 115;
            int searchWidth = 125;
            int spacing = 10;

            btnReset.Width = resetWidth;
            btnSearch.Width = searchWidth;

            btnReset.Left = width - resetWidth;
            btnSearch.Left = btnReset.Left - searchWidth - spacing;

            int searchBoxWidth = btnSearch.Left - spacing;

            if (searchBoxWidth < 220)
                searchBoxWidth = 220;

            SearchBox.Left = 0;
            SearchBox.Width = searchBoxWidth;

            SearchBox.Top = 12;
            btnSearch.Top = 12;
            btnReset.Top = 12;
        }

        protected Label AddLabel(string text, int top)
        {
            Label label = UiFactory.Label(text);
            label.Location = new Point(18, top);
            FormCard.Controls.Add(label);
            return label;
        }

        protected ModernTextBox AddTextBox(string placeholder, int top)
        {
            ModernTextBox textBox = UiFactory.TextBox(placeholder);
            textBox.Location = new Point(18, top);
            textBox.Width = 350;
            FormCard.Controls.Add(textBox);
            return textBox;
        }

        protected ComboBox AddComboBox(int top, params string[] items)
        {
            ComboBox combo = UiFactory.ComboBox();
            combo.Location = new Point(18, top);
            combo.Width = 350;
            combo.Items.AddRange(items);

            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;

            FormCard.Controls.Add(combo);
            return combo;
        }

        protected DateTimePicker AddDatePicker(int top)
        {
            DateTimePicker picker = new DateTimePicker
            {
                Location = new Point(18, top),
                Width = 350,
                Font = Theme.NormalFont,
                Format = DateTimePickerFormat.Short
            };

            FormCard.Controls.Add(picker);
            return picker;
        }

        protected void RefreshEmptyState()
        {
            bool isEmpty = Grid.Rows.Count == 0;

            EmptyState.Visible = isEmpty;

            if (isEmpty)
                EmptyState.BringToFront();
            else
                Grid.BringToFront();
        }

        protected virtual void OnSave()
        {
            ShowNotImplemented();
        }

        protected virtual void OnUpdate()
        {
            ShowNotImplemented();
        }

        protected virtual void OnDelete()
        {
            ShowNotImplemented();
        }

        protected virtual void OnClear()
        {
            ClearInputs();
        }

        protected virtual void OnSearch(string searchText)
        {
            ShowNotImplemented();
        }

        protected virtual void ClearInputs()
        {
        }
    }
}