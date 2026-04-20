using System;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;

namespace PCWorkshopApp
{
    internal static class ValidationHelper
    {
        public static bool RequireText(string raw, string fieldName, out string value)
        {
            value = (raw ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show($"Поле «{fieldName}» обязательно для заполнения.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        public static bool TryFormatRussianPhone(string raw, out string formatted)
        {
            formatted = null;

            if (string.IsNullOrWhiteSpace(raw))
                return false;

            var digits = new string(raw.Where(char.IsDigit).ToArray());

            if (digits.Length == 11 && (digits[0] == '7' || digits[0] == '8'))
                digits = digits.Substring(1);

            if (digits.Length != 10)
                return false;

            formatted = $"+7 ({digits.Substring(0, 3)}) {digits.Substring(3, 3)}-{digits.Substring(6, 2)}-{digits.Substring(8, 2)}";
            return true;
        }

        public static string NormalizeContact(string raw)
        {
            raw = (raw ?? string.Empty).Trim();

            if (TryFormatRussianPhone(raw, out string phone))
                return phone;

            return raw;
        }

        public static bool IsValidEmail(string raw)
        {
            raw = (raw ?? string.Empty).Trim();

            if (raw.Length == 0)
                return false;

            try
            {
                var address = new MailAddress(raw);
                return string.Equals(address.Address, raw, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static bool TryParseDecimal(string raw, out decimal value)
        {
            raw = (raw ?? string.Empty).Trim();

            return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                || decimal.TryParse(raw.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        public static bool TryParseInt(string raw, out int value)
        {
            raw = (raw ?? string.Empty).Trim();
            return int.TryParse(raw, NumberStyles.Integer, CultureInfo.CurrentCulture, out value)
                || int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        public static bool TryGetPositiveDecimal(string raw, string fieldName, out decimal value)
        {
            if (!TryParseDecimal(raw, out value) || value <= 0)
            {
                MessageBox.Show($"Поле «{fieldName}» должно быть числом больше нуля.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                value = 0;
                return false;
            }

            return true;
        }

        public static bool TryGetNonNegativeInt(string raw, string fieldName, out int value)
        {
            if (!TryParseInt(raw, out value) || value < 0)
            {
                MessageBox.Show($"Поле «{fieldName}» должно быть целым числом 0 или больше.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                value = 0;
                return false;
            }

            return true;
        }

        public static bool RequireSelection<T>(ComboBox comboBox, string fieldName, out T selected) where T : class
        {
            selected = comboBox.SelectedItem as T;
            if (selected == null)
            {
                MessageBox.Show($"Выберите значение в поле «{fieldName}».", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }
    }
}
