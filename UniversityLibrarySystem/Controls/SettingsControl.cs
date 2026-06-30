using System.Drawing;
using System.Windows.Forms;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
using UniversityLibrarySystem.UI;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Controls
{
    public class SettingsControl : BasePageControl, IRefreshable
    {
        private readonly SettingsService _settingsService = new SettingsService();

        private NumericUpDown numDefaultBorrowDays;
        private NumericUpDown numFinePerDay;
        private NumericUpDown numMaxBorrowedBooks;
        private NumericUpDown numReservationExpiryDays;

        public SettingsControl()
        {
            SetHeader("Settings", "Configure library rules and operational defaults.");

            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            RoundedPanel card = UiFactory.Card();
            card.Dock = DockStyle.Top;
            card.Height = 330;

            AddFieldLabel(card, "Default Borrow Days", 26);
            numDefaultBorrowDays = CreateNumberBox(30, 55, 1, 90, 0);

            AddFieldLabel(card, "Fine Per Day", 96);
            numFinePerDay = CreateNumberBox(30, 125, 0, 1000, 2);

            AddFieldLabel(card, "Max Borrowed Books", 166);
            numMaxBorrowedBooks = CreateNumberBox(30, 195, 1, 50, 0);

            AddFieldLabel(card, "Reservation Expiry Days", 236);
            numReservationExpiryDays = CreateNumberBox(30, 265, 1, 90, 0);

            ModernButton btnSave = UiFactory.PrimaryButton("Save Settings");
            btnSave.IconImage = IconProvider.Load("save.png");
            btnSave.Left = 320;
            btnSave.Top = 265;
            btnSave.Width = 160;
            btnSave.Click += delegate
            {
                SaveSettings();
            };

            card.Controls.Add(numDefaultBorrowDays);
            card.Controls.Add(numFinePerDay);
            card.Controls.Add(numMaxBorrowedBooks);
            card.Controls.Add(numReservationExpiryDays);
            card.Controls.Add(btnSave);

            BodyPanel.Controls.Add(card);
        }

        private void AddFieldLabel(Control parent, string text, int top)
        {
            Label label = UiFactory.Label(text);
            label.Left = 30;
            label.Top = top;
            parent.Controls.Add(label);
        }

        private NumericUpDown CreateNumberBox(int left, int top, decimal minimum, decimal maximum, int decimalPlaces)
        {
            NumericUpDown input = new NumericUpDown
            {
                Left = left,
                Top = top,
                Width = 240,
                Height = 36,
                Minimum = minimum,
                Maximum = maximum,
                DecimalPlaces = decimalPlaces,
                Font = Theme.NormalFont
            };

            return input;
        }

        public void RefreshData()
        {
            AppSettings settings = _settingsService.GetSettings();

            numDefaultBorrowDays.Value = settings.DefaultBorrowDays;
            numFinePerDay.Value = settings.FinePerDay;
            numMaxBorrowedBooks.Value = settings.MaxBorrowedBooks;
            numReservationExpiryDays.Value = settings.ReservationExpiryDays;
        }

        private void SaveSettings()
        {
            AppSettings settings = new AppSettings
            {
                DefaultBorrowDays = (int)numDefaultBorrowDays.Value,
                FinePerDay = numFinePerDay.Value,
                MaxBorrowedBooks = (int)numMaxBorrowedBooks.Value,
                ReservationExpiryDays = (int)numReservationExpiryDays.Value
            };

            ValidationResult result = _settingsService.SaveSettings(settings);

            if (!result.IsValid)
            {
                ToastService.Error(result.GetErrorMessage());
                return;
            }

            ToastService.Info("Settings saved successfully.");
        }
    }
}