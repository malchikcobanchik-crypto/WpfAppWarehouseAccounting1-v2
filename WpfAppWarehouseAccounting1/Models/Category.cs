using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace WpfAppWarehouseAccounting1.Models
{
    /// <summary>
    /// Модель категории товаров.
    /// Соответствует таблице "Categories" в базе данных PostgreSQL.
    /// </summary>
    /// <remarks>
    /// Каждая категория может содержать множество товаров.
    /// Название категории должно быть уникальным и не превышать 100 символов.
    /// </remarks>
    public class Category : INotifyPropertyChanged
    {
        private int _id;
        private string _name;

        /// <summary>
        /// Уникальный идентификатор категории (первичный ключ).
        /// </summary>
        [Key]
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Название категории (например, «Процессор», «Видеокарта», «Оперативная память»).
        /// Обязательное поле, максимум 100 символов.
        /// </summary>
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