using System.Drawing;
using System.Windows.Forms;
using UniversityLibrarySystem.UI;

namespace UniversityLibrarySystem.Controls
{
    public class BasePageControl : UserControl
    {
        protected Panel HeaderPanel = new Panel();
        protected Panel BodyPanel = new Panel();
        protected Label PageTitle = new Label();
        protected Label PageSubtitle = new Label();

        public BasePageControl()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;

            BuildBaseLayout();
        }

        private void BuildBaseLayout()
        {
            HeaderPanel.Dock = DockStyle.Top;
            HeaderPanel.Height = 98;
            HeaderPanel.Padding = new Padding(28, 18, 28, 8);
            HeaderPanel.BackColor = Theme.Background;

            PageTitle.AutoSize = false;
            PageTitle.Font = Theme.TitleFont;
            PageTitle.ForeColor = Theme.Text;
            PageTitle.Location = new Point(28, 16);
            PageTitle.Size = new Size(900, 34);
            PageTitle.TextAlign = ContentAlignment.MiddleLeft;
            PageTitle.AutoEllipsis = true;

            PageSubtitle.AutoSize = false;
            PageSubtitle.Font = Theme.NormalFont;
            PageSubtitle.ForeColor = Theme.MutedText;
            PageSubtitle.Location = new Point(30, 56);
            PageSubtitle.Size = new Size(1000, 28);
            PageSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            PageSubtitle.AutoEllipsis = true;

            HeaderPanel.Controls.Add(PageTitle);
            HeaderPanel.Controls.Add(PageSubtitle);

            BodyPanel.Dock = DockStyle.Fill;
            BodyPanel.Padding = new Padding(28);
            BodyPanel.BackColor = Theme.Background;

            Controls.Add(BodyPanel);
            Controls.Add(HeaderPanel);

            Resize += delegate
            {
                PageTitle.Width = Width - 80;
                PageSubtitle.Width = Width - 80;
            };
        }

        protected void SetHeader(string title, string subtitle)
        {
            PageTitle.Text = title;
            PageSubtitle.Text = subtitle;
        }

        protected RoundedPanel CreateCard()
        {
            RoundedPanel card = UiFactory.Card();
            card.Dock = DockStyle.Top;
            card.Height = 160;
            return card;
        }

        protected void ShowNotImplemented()
        {
            ToastService.Info("This action will be connected later.");
        }
    }
}