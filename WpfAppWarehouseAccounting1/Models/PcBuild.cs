using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace WpfAppWarehouseAccounting1.Models
{
    public class PcBuild
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(250)]
        public string Name { get; set; } = "Новая сборка";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ClientPrice { get; set; }

        [NotMapped]
        public Dictionary<string, BuildComponent> Components { get; set; } = new();

        public string ComponentsJson { get; set; } = "[]";
    }

    public class BuildComponent
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}