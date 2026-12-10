using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace WpfAppWarehouseAccounting1.Models
{
    public class Category : INotifyPropertyChanged
    {
        private int _id;
        private string _name;

        [Key]
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        [Required]
        [MaxLength(100)]
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}