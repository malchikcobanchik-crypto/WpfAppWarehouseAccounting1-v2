using Xunit;
using System;
using System.Globalization;
using WpfAppWarehouseAccounting1.Converters;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Tests.Converters
{
    public class OperationTypeConverterTests
    {
        private readonly OperationTypeConverter _converter = new();

        [Fact]
        public void Convert_Incoming_ВозвращаетПриход()
        {
            var result = _converter.Convert(OperationType.Incoming, typeof(string), null, CultureInfo.CurrentCulture);
            Assert.Equal("Приход", result);
        }

        [Fact]
        public void Convert_Outgoing_ВозвращаетРасход()
        {
            var result = _converter.Convert(OperationType.Outgoing, typeof(string), null, CultureInfo.CurrentCulture);
            Assert.Equal("Расход", result);
        }

        [Fact]
        public void Convert_НеверноеЗначение_ВозвращаетНеизвестно()
        {
            var result = _converter.Convert("abc", typeof(string), null, CultureInfo.CurrentCulture);
            Assert.Equal("Неизвестно", result);
        }

        [Fact]
        public void ConvertBack_ВыбрасываетNotImplemented()
        {
            Assert.Throws<NotImplementedException>(() =>
                _converter.ConvertBack("Приход", typeof(OperationType), null, CultureInfo.CurrentCulture));
        }
    }

    public class UtcToLocalConverterTests
    {
        private readonly UtcToLocalConverter _converter = new();

        [Fact]
        public void Convert_UtcDateTime_КонвертируетВЛокальное()
        {
            var utc = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
            var result = _converter.Convert(utc, typeof(DateTime), null, CultureInfo.CurrentCulture);

            Assert.IsType<DateTime>(result);
            Assert.Equal(DateTimeKind.Local, ((DateTime)result).Kind);
        }

        [Fact]
        public void Convert_НеDateTime_ВозвращаетКакЕсть()
        {
            var result = _converter.Convert("test", typeof(string), null, CultureInfo.CurrentCulture);
            Assert.Equal("test", result);
        }

        [Fact]
        public void ConvertBack_LocalDateTime_КонвертируетВUtc()
        {
            var local = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Local);
            var result = _converter.ConvertBack(local, typeof(DateTime), null, CultureInfo.CurrentCulture);

            Assert.IsType<DateTime>(result);
            Assert.Equal(DateTimeKind.Utc, ((DateTime)result).Kind);
        }
    }
}