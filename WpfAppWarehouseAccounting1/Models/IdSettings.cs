using System.ComponentModel.DataAnnotations;

namespace WpfAppWarehouseAccounting1.Models
{
    /// <summary>
    /// Модель настроек счётчиков идентификаторов.
    /// Соответствует таблице "Settings" в базе данных PostgreSQL.
    /// </summary>
    /// <remarks>
    /// Таблица содержит единственную запись с Id = 1.
    /// Используется для генерации уникальных идентификаторов
    /// при создании новых товаров и операций, чтобы избежать
    /// конфликтов ключей в PostgreSQL.
    /// </remarks>
    public class IdSettings
    {
        /// <summary>
        /// Идентификатор записи. Всегда равен 1 (единственная запись в таблице).
        /// </summary>
        [Key]
        public int Id { get; set; } = 1;

        /// <summary>
        /// Следующий свободный идентификатор для нового товара.
        /// Инкрементируется при каждом добавлении товара.
        /// </summary>
        public int NextProductId { get; set; }

        /// <summary>
        /// Следующий свободный идентификатор для новой операции.
        /// Инкрементируется при каждом добавлении операции прихода/расхода.
        /// </summary>
        public int NextOperationId { get; set; }
    }
}