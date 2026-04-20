using System;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Data;

namespace PCWorkshopApp
{
    public sealed class ComboBoxDisplayValueConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length == 0)
                return string.Empty;

            var item = values[0];
            if (item == null || item == DependencyProperty.UnsetValue)
                return string.Empty;

            var displayMemberPath = values.Length > 1 ? values[1] as string : null;

            if (string.IsNullOrWhiteSpace(displayMemberPath))
                return item.ToString();

            object current = item;

            foreach (var part in displayMemberPath.Split('.'))
            {
                if (current == null)
                    return string.Empty;

                var type = current.GetType();
                var property = type.GetProperty(part, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                if (property == null)
                    return current.ToString();

                current = property.GetValue(current, null);
            }

            return current?.ToString() ?? string.Empty;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
