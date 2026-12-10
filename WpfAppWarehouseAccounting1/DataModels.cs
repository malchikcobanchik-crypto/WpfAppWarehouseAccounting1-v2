using System;
using System.Collections.Generic;

namespace WpfAppWarehouseAccounting1
{
    public class WarehouseData
    {
        public List<ProductJson> Products { get; set; } = new List<ProductJson>();
        public List<OperationJson> Operations { get; set; } = new List<OperationJson>();
        public List<CategoryJson> Categories { get; set; } = new List<CategoryJson>();
        public int NextProductId { get; set; } = 1;
        public int NextOperationId { get; set; } = 1;
    }

    public class ProductJson
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int MinStock { get; set; }
    }

    public class OperationJson
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Type { get; set; } 
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Comment { get; set; }
    }

    public class CategoryJson
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}