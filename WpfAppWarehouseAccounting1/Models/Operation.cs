using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WpfAppWarehouseAccounting1.Models
{
    /// <summary>
    /// Перечисление типов операций движения товара на складе.
    /// </summary>
    public enum OperationType
    {
        /// <summary>
        /// Операция прихода товара на склад (увеличивает остаток).
        /// Значение 0 сохраняется в базе данных.
        /// </summary>
        Incoming,

        /// <summary>
        /// Операция расхода товара со склада (уменьшает остаток).
        /// Значение 1 сохраняется в базе данных.
        /// </summary>
        Outgoing
    }

    /// <summary>
    /// Модель операции движения товара (приход или расход).
    /// Соответствует таблице "Operations" в базе данных PostgreSQL.
    /// </summary>
    /// <remarks>
    /// Каждая операция связана с конкретным товаром через ProductId.
    /// Название товара (ProductName) дублируется для сохранения истории —
    /// даже если товар будет переименован или удалён, запись операции сохранит
    /// актуальное на момент операции название.
    /// Дата операции хранится в формате UTC для корректной работы с PostgreSQL.
    /// </remarks>
    public class Operation
    {
        /// <summary>
        /// Уникальный идентификатор операции (первичный ключ).
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор товара, к которому относится операция.
        /// Внешний ключ на таблицу Products.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Название товара на момент совершения операции.
        /// Сохраняется для исторической справки, максимум 250 символов.
        /// </summary>
        [MaxLength(250)]
        public string ProductName { get; set; }

        /// <summary>
        /// Тип операции: <see cref="OperationType.Incoming"/> (приход)
        /// или <see cref="OperationType.Outgoing"/> (расход).
        /// </summary>
        public OperationType Type { get; set; }

        /// <summary>
        /// Количество товара в операции.
        /// Поддерживает дробные значения (точность 2 знака после запятой).
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// Дата и время совершения операции.
        /// Хранится в формате UTC для совместимости с типом
        /// "timestamp with time zone" в PostgreSQL.
        /// По умолчанию — текущее время в момент создания объекта.
        /// </summary>
        public DateTime Date { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Комментарий к операции (например, «продажа клиенту Иванову»,
        /// «поставка от ООО "Комплектующие"»). Максимум 500 символов.
        /// </summary>
        [MaxLength(500)]
        public string Comment { get; set; }
    }
}