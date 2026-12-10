using Xunit;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Tests.Models
{
    public class OperationTests
    {
        [Fact]
        public void Operation_ИмеетЗначениеПоУмолчанию()
        {
            var op = new Operation();
            Assert.NotEqual(default, op.Date);
        }

        [Fact]
        public void OperationType_Incoming_РавенНулю()
        {
            Assert.Equal(0, (int)OperationType.Incoming);
        }

        [Fact]
        public void OperationType_Outgoing_РавенОдному()
        {
            Assert.Equal(1, (int)OperationType.Outgoing);
        }

        [Fact]
        public void Operation_СохраняетВсеСвойства()
        {
            var op = new Operation
            {
                Id = 1,
                ProductId = 10,
                ProductName = "Тестовый товар",
                Type = OperationType.Incoming,
                Quantity = 5,
                Comment = "Тестовый комментарий"
            };

            Assert.Equal(1, op.Id);
            Assert.Equal(10, op.ProductId);
            Assert.Equal("Тестовый товар", op.ProductName);
            Assert.Equal(OperationType.Incoming, op.Type);
            Assert.Equal(5, op.Quantity);
            Assert.Equal("Тестовый комментарий", op.Comment);
        }
    }
}