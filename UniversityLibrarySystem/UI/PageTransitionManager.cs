using System.Windows.Forms;

namespace UniversityLibrarySystem.UI
{
    public static class PageTransitionManager
    {
        public static void SwitchTo(Panel hostPanel, UserControl nextControl)
        {
            if (hostPanel == null || nextControl == null)
                return;

            hostPanel.SuspendLayout();

            try
            {
                foreach (Control control in hostPanel.Controls)
                {
                    control.Visible = false;
                }

                if (!hostPanel.Controls.Contains(nextControl))
                {
                    nextControl.Dock = DockStyle.Fill;
                    nextControl.Visible = false;
                    hostPanel.Controls.Add(nextControl);
                }

                nextControl.Dock = DockStyle.Fill;
                nextControl.Visible = true;
                nextControl.BringToFront();

                nextControl.PerformLayout();
            }
            finally
            {
                hostPanel.ResumeLayout(true);
                hostPanel.Invalidate();
            }
        }
    }
}