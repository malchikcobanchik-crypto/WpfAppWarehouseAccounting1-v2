using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WpfAppWarehouseAccounting1.Models
{
    public enum OperationType
    {
        Incoming,
        Outgoing
    }

    public class Operation
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }

        [MaxLength(250)]
        public string ProductName { get; set; }

        public OperationType Type { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string Comment { get; set; }
    }
}