using System;
using System.Globalization;
using System.Windows.Data;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Converters
{
    /// <summary>
    /// Конвертер для отображения типа операции (<see cref="OperationType"/>)
    /// в человеко-читаемом виде в интерфейсе WPF.
    /// </summary>
    /// <remarks>
    /// Используется в DataGrid колонке "Тип" для замены числового значения
    /// (0 — Incoming, 1 — Outgoing) на русскоязычную строку.
    /// Конвертер работает только в одну сторону (Convert),
    /// обратное преобразование (ConvertBack) не реализовано,
    /// так как тип операции не редактируется пользователем напрямую.
    /// </remarks>
    /// <example>
    /// Использование в XAML:
    /// <code>
    /// &lt;DataGridTextColumn Header="Тип"
    ///     Binding="{Binding Type, Converter={StaticResource OperationTypeConverter}}"
    ///     Width="100"/&gt;
    /// </code>
    /// </example>
    public class OperationTypeConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение <see cref="OperationType"/> в строковое представление
        /// для отображения в пользовательском интерфейсе.
        /// </summary>
        /// <param name="value">
        /// Исходное значение типа <see cref="OperationType"/>
        /// (Incoming или Outgoing).
        /// </param>
        /// <param name="targetType">Целевой тип (обычно <see cref="string"/>).</param>
        /// <param name="parameter">Не используется.</param>
        /// <param name="culture">Культура для локализации (не используется).</param>
        /// <returns>
        /// Строковое представление типа операции:
        /// <list type="bullet">
        ///   <item><description><see cref="OperationType.Incoming"/> → «Приход»</description></item>
        ///   <item><description><see cref="OperationType.Outgoing"/> → «Расход»</description></item>
        ///   <item><description>Любое другое значение → «Неизвестно»</description></item>
        /// </list>
        /// </returns>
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

        /// <summary>
        /// Обратное преобразование не реализовано, так как тип операции
        /// не редактируется пользователем через интерфейс.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Целевой тип.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура.</param>
        /// <exception cref="NotImplementedException">
        /// Всегда выбрасывается, так как метод не поддерживается.
        /// </exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}