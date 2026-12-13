using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfAppWarehouseAccounting1.Converters
{
    /// <summary>
    /// Конвертер между временем в формате UTC и локальным временем пользователя.
    /// </summary>
    /// <remarks>
    /// PostgreSQL хранит даты в формате <c>timestamp with time zone</c>,
    /// что требует использования UTC. Однако в пользовательском интерфейсе
    /// удобнее отображать локальное время.
    /// <para>
    /// Этот конвертер решает проблему несоответствия:
    /// <list type="bullet">
    ///   <item><description><see cref="Convert"/> — UTC → Local (для отображения в DataGrid)</description></item>
    ///   <item><description><see cref="ConvertBack"/> — Local → UTC (для сохранения в БД)</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Также решает ошибку Npgsql:
    /// <c>"Cannot write DateTime with Kind=Local to PostgreSQL type
    /// 'timestamp with time zone', only UTC is supported"</c>.
    /// </para>
    /// </remarks>
    /// <example>
    /// Использование в XAML:
    /// <code>
    /// &lt;DataGridTextColumn Header="Дата"
    ///     Binding="{Binding Date,
    ///         Converter={StaticResource UtcToLocalConverter},
    ///         StringFormat=dd.MM.yyyy HH:mm}"
    ///     Width="150"/&gt;
    /// </code>
    /// </example>
    public class UtcToLocalConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует время UTC в локальное время для отображения в интерфейсе.
        /// </summary>
        /// <param name="value">
        /// Исходное значение типа <see cref="DateTime"/>.
        /// Если значение имеет <see cref="DateTimeKind.Utc"/>, оно конвертируется
        /// в локальное время. Иначе возвращается без изменений.
        /// </param>
        /// <param name="targetType">Целевой тип (обычно <see cref="DateTime"/>).</param>
        /// <param name="parameter">Не используется.</param>
        /// <param name="culture">Культура для форматирования (не используется).</param>
        /// <returns>
        /// Локальное время, если исходное значение было в UTC;
        /// иначе — исходное значение без изменений.
        /// </returns>
        /// <remarks>
        /// Если передано не-<see cref="DateTime"/> значение (например, <see cref="string"/>),
        /// оно возвращается без изменений, чтобы не вызывать ошибок привязки данных.
        /// </remarks>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dt && dt.Kind == DateTimeKind.Utc)
            {
                return dt.ToLocalTime();
            }
            return value;
        }

        /// <summary>
        /// Преобразует локальное время в UTC для сохранения в базу данных PostgreSQL.
        /// </summary>
        /// <param name="value">
        /// Исходное значение типа <see cref="DateTime"/> в локальном времени.
        /// </param>
        /// <param name="targetType">Целевой тип (обычно <see cref="DateTime"/>).</param>
        /// <param name="parameter">Не используется.</param>
        /// <param name="culture">Культура (не используется).</param>
        /// <returns>
        /// Время в формате UTC, готовое для сохранения в PostgreSQL.
        /// Если передано не-<see cref="DateTime"/> значение, оно возвращается без изменений.
        /// </returns>
        /// <remarks>
        /// Используется при двунаправленной привязке данных (TwoWay Binding),
        /// когда пользователь редактирует дату в интерфейсе и нужно сохранить
        /// её в правильном формате в базу данных.
        /// </remarks>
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