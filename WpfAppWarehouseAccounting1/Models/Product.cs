using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace WpfAppWarehouseAccounting1.Models
{
    /// <summary>
    /// Модель товара на складе.
    /// Соответствует таблице "Products" в базе данных PostgreSQL.
    /// </summary>
    /// <remarks>
    /// Товар характеризуется названием, категорией, ценой и остатками.
    /// Вычисляемые свойства <see cref="TotalValue"/> и <see cref="NeedsOrder"/>
    /// не хранятся в базе данных — они рассчитываются на лету
    /// и обновляются через механизм <see cref="INotifyPropertyChanged"/>.
    /// </remarks>
    public class Product : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _category;
        private decimal _price;
        private decimal _minStock;
        private decimal _currentStock;

        /// <summary>
        /// Уникальный идентификатор товара (первичный ключ).
        /// </summary>
        [Key]
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Название товара (например, «Ryzen 5 7500F», «RTX 4060 8GB»).
        /// Максимум 250 символов.
        /// </summary>
        [MaxLength(250)]
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Категория товара (например, «Процессор», «Видеокарта»).
        /// Максимум 100 символов.
        /// </summary>
        [MaxLength(100)]
        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Закупочная цена товара в рублях.
        /// Точность: 2 знака после запятой.
        /// При изменении автоматически пересчитывается <see cref="TotalValue"/>.
        /// </summary>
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

        /// <summary>
        /// Минимально допустимый остаток товара.
        /// Если текущий остаток опускается ниже этого значения,
        /// товар помечается как требующий заказа
        /// (свойство <see cref="NeedsOrder"/> становится true).
        /// Точность: 2 знака после запятой.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal MinStock
        {
            get => _minStock;
            set { _minStock = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Текущий остаток товара на складе.
        /// Пересчитывается автоматически при добавлении операций
        /// прихода и расхода через метод RecalculateStock() в ViewModel.
        /// Точность: 2 знака после запятой.
        /// </summary>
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

        /// <summary>
        /// Признак необходимости заказа товара.
        /// Возвращает true, если текущий остаток меньше минимального.
        /// Не сохраняется в базе данных (атрибут <see cref="NotMappedAttribute"/>).
        /// </summary>
        [NotMapped]
        public bool NeedsOrder => CurrentStock < MinStock;

        /// <summary>
        /// Сумма позиции — произведение цены на текущий остаток.
        /// Используется для расчёта общей стоимости склада.
        /// Не сохраняется в базе данных (атрибут <see cref="NotMappedAttribute"/>).
        /// </summary>
        [NotMapped]
        public decimal TotalValue => Price * CurrentStock;

        /// <summary>
        /// Событие, возникающее при изменении любого свойства объекта.
        /// Используется механизмом WPF Data Binding для обновления интерфейса.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Вызывает событие <see cref="PropertyChanged"/> для указанного свойства.
        /// </summary>
        /// <param name="prop">
        /// Имя изменившегося свойства.
        /// Если параметр не передан, используется имя вызывающего свойства
        /// (автоматически определяется через <see cref="CallerMemberNameAttribute"/>).
        /// </param>
        public void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}