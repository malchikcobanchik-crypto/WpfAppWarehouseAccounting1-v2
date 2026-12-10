using Xunit;
using WpfAppWarehouseAccounting1.Models;  // ← ВАЖНО!

namespace WpfAppWarehouseAccounting1.Tests.Models
{
    public class ProductTests
    {
        [Fact]
        public void TotalValue_СчитаетПравильно()
        {
            var product = new Product { Price = 1500, CurrentStock = 3 };
            Assert.Equal(4500, product.TotalValue);
        }

        [Fact]
        public void TotalValue_ПриНулевомОстатке_ВозвращаетНоль()
        {
            var product = new Product { Price = 1500, CurrentStock = 0 };
            Assert.Equal(0, product.TotalValue);
        }

        [Fact]
        public void NeedsOrder_КогдаОстатокМеньшеМинимума_ВозвращаетTrue()
        {
            var product = new Product { MinStock = 10, CurrentStock = 5 };
            Assert.True(product.NeedsOrder);
        }

        [Fact]
        public void NeedsOrder_КогдаОстатокБольшеМинимума_ВозвращаетFalse()
        {
            var product = new Product { MinStock = 10, CurrentStock = 15 };
            Assert.False(product.NeedsOrder);
        }

        [Fact]
        public void PropertyChanged_СрабатываетПриИзмененииЦены()
        {
            var product = new Product();
            var changedProperties = new List<string>();
            product.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName);

            product.Price = 1000;

            Assert.Contains("Price", changedProperties);
            Assert.Contains("TotalValue", changedProperties);
        }

        [Fact]
        public void PropertyChanged_СрабатываетПриИзмененииОстатка()
        {
            var product = new Product();
            var changedProperties = new List<string>();
            product.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName);

            product.CurrentStock = 5;

            Assert.Contains("CurrentStock", changedProperties);
            Assert.Contains("NeedsOrder", changedProperties);
            Assert.Contains("TotalValue", changedProperties);
        }
    }
}