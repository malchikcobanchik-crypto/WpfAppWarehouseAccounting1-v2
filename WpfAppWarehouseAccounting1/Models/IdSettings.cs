using System.ComponentModel.DataAnnotations;

namespace WpfAppWarehouseAccounting1.Models
{
    public class IdSettings
    {
        [Key]
        public int Id { get; set; } = 1;

        public int NextProductId { get; set; }
        public int NextOperationId { get; set; }
    }
}