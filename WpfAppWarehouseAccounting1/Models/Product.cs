using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace WpfAppWarehouseAccounting1.Models
{
    public class Product : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _category;
        private decimal _price;
        private decimal _minStock;
        private decimal _currentStock;

        [Key]
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        [MaxLength(250)]
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        [MaxLength(100)]
        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price
        {
            get => _price;
            set
            {
                _price = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalValue));
            }
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MinStock
        {
            get => _minStock;
            set { _minStock = value; OnPropertyChanged(); }
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentStock
        {
            get => _currentStock;
            set
            {
                _currentStock = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(NeedsOrder));
                OnPropertyChanged(nameof(TotalValue));
            }
        }

        [NotMapped]
        public bool NeedsOrder => CurrentStock < MinStock;

        [NotMapped]
        public decimal TotalValue => Price * CurrentStock;

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}