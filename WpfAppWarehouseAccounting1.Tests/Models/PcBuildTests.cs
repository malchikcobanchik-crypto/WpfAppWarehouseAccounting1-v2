using Xunit;
using System.Text.Json;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Tests.Models
{
    public class PcBuildTests
    {
        [Fact]
        public void PcBuild_ИмеетИмяПоУмолчанию()
        {
            var build = new PcBuild();
            Assert.Equal("Новая сборка", build.Name);
        }

        [Fact]
        public void PcBuild_ИмеетДатуСоздания()
        {
            var build = new PcBuild();
            Assert.NotEqual(default, build.CreatedDate);
        }

        [Fact]
        public void PcBuild_ComponentsJson_ПоУмолчаниюПустойМассив()
        {
            var build = new PcBuild();
            Assert.Equal("[]", build.ComponentsJson);
        }

        [Fact]
        public void PcBuild_ComponentsJson_МожноЗаписатьВручную()
        {
            var build = new PcBuild();
            var components = new Dictionary<string, BuildComponent>
            {
                ["Процессор"] = new BuildComponent
                {
                    ProductId = 1,
                    Name = "Ryzen 5",
                    Price = 15000
                }
            };

            build.ComponentsJson = JsonSerializer.Serialize(components);

            Assert.Contains("Ryzen 5", build.ComponentsJson);
            Assert.Contains("15000", build.ComponentsJson);
        }

        [Fact]
        public void PcBuild_ComponentsJson_МожноПрочитатьВручную()
        {
            var build = new PcBuild();
            build.ComponentsJson = "[{\"ProductId\":1,\"Name\":\"Test\",\"Price\":100}]";
            var components = JsonSerializer.Deserialize<List<BuildComponent>>(build.ComponentsJson);

            Assert.NotNull(components);
            Assert.Single(components);
            Assert.Equal("Test", components[0].Name);
            Assert.Equal(100, components[0].Price);
        }

        [Fact]
        public void PcBuild_Components_СловарьРаботает()
        {
            var build = new PcBuild();
            build.Components["Процессор"] = new BuildComponent
            {
                ProductId = 1,
                Name = "Ryzen 5",
                Price = 15000
            };

            Assert.Single(build.Components);
            Assert.Equal("Ryzen 5", build.Components["Процессор"].Name);
        }

        [Fact]
        public void PcBuild_TotalPrice_МожноУстановить()
        {
            var build = new PcBuild();
            build.TotalPrice = 50000;
            Assert.Equal(50000, build.TotalPrice);
        }

        [Fact]
        public void PcBuild_ClientPrice_МожноУстановить()
        {
            var build = new PcBuild();
            build.ClientPrice = 60000;
            Assert.Equal(60000, build.ClientPrice);
        }
    }
}