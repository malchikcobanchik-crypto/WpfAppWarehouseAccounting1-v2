using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfAppWarehouseAccounting1.Converters
{
    public class UtcToLocalConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dt && dt.Kind == DateTimeKind.Utc)
            {
                return dt.ToLocalTime();
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dt)
            {
                return dt.ToUniversalTime();
            }
            return value;
        }
    }
}