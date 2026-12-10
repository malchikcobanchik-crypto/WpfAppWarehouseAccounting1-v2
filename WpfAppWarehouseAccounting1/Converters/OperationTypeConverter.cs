using System;
using System.Globalization;
using System.Windows.Data;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Converters
{
    public class OperationTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is OperationType type)
            {
                return type switch
                {
                    OperationType.Incoming => "Приход",
                    OperationType.Outgoing => "Расход",
                    _ => value.ToString()
                };
            }
            return "Неизвестно";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}