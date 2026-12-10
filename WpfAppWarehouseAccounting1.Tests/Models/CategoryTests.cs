using Xunit;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Tests.Models
{
    public class CategoryTests
    {
        [Fact]
        public void Category_СохраняетИмя()
        {
            var cat = new Category { Id = 1, Name = "Процессор" };
            Assert.Equal("Процессор", cat.Name);
        }

        [Fact]
        public void Category_PropertyChanged_Срабатывает()
        {
            var cat = new Category();
            bool changed = false;
            cat.PropertyChanged += (s, e) => changed = true;
            cat.Name = "Видеокарта";
            Assert.True(changed);
        }
    }
}