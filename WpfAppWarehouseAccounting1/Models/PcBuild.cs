using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace WpfAppWarehouseAccounting1.Models
{
    /// <summary>
    /// Модель сборки персонального компьютера.
    /// Соответствует таблице "Builds" в базе данных PostgreSQL.
    /// </summary>
    /// <remarks>
    /// Сборка состоит из набора комплектующих (процессор, видеокарта и т.д.),
    /// которые хранятся в виде JSON-строки в поле ComponentsJson.
    /// Словарь Components (не маппится в БД) используется для удобной работы
    /// в памяти приложения.
    /// </remarks>
    public class PcBuild
    {
        /// <summary>
        /// Уникальный идентификатор сборки (первичный ключ).
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Название сборки (например, «Игровой ПК Ryzen 5 + RTX 4060»).
        /// Обязательное поле, максимум 250 символов.
        /// По умолчанию — «Новая сборка».
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string Name { get; set; } = "Новая сборка";

        /// <summary>
        /// Дата и время создания сборки.
        /// По умолчанию — текущее локальное время.
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Себестоимость сборки — сумма закупочных цен всех компонентов.
        /// Точность: 2 знака после запятой.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Цена сборки для клиента — себестоимость плюс наценка.
        /// Точность: 2 знака после запятой.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal ClientPrice { get; set; }

        /// <summary>
        /// Словарь компонентов сборки. Ключ — название слота
        /// (например, «Процессор»), значение — объект <see cref="BuildComponent"/>.
        /// Не сохраняется в базе данных (атрибут <see cref="NotMappedAttribute"/>).
        /// </summary>
        [NotMapped]
        public Dictionary<string, BuildComponent> Components { get; set; } = new();

        /// <summary>
        /// Сериализованное представление компонентов в формате JSON.
        /// Сохраняется в базе данных в поле типа TEXT.
        /// По умолчанию — пустой массив «[]».
        /// </summary>
        public string ComponentsJson { get; set; } = "[]";

        /// <summary>
        /// Сериализует словарь <see cref="Components"/> в JSON-строку
        /// и записывает результат в поле <see cref="ComponentsJson"/>.
        /// Вызывается перед сохранением сборки в базу данных.
        /// </summary>
        public void SerializeComponents()
        {
            ComponentsJson = JsonSerializer.Serialize(Components);
        }

        /// <summary>
        /// Десериализует JSON-строку из поля <see cref="ComponentsJson"/>
        /// и заполняет словарь <see cref="Components"/>.
        /// Вызывается после загрузки сборки из базы данных.
        /// </summary>
        public void DeserializeComponents()
        {
            if (!string.IsNullOrEmpty(ComponentsJson) && ComponentsJson != "[]")
            {
                try
                {
                    var list = JsonSerializer.Deserialize<List<BuildComponent>>(ComponentsJson);
                    Components = list?.ToDictionary(
                        c => c.Name ?? $"Component_{c.ProductId}",
                        c => c) ?? new Dictionary<string, BuildComponent>();
                }
                catch
                {
                    Components = new Dictionary<string, BuildComponent>();
                }
            }
            else
            {
                Components = new Dictionary<string, BuildComponent>();
            }
        }
    }

    /// <summary>
    /// Модель компонента сборки ПК (процессор, видеокарта и т.д.).
    /// Не имеет собственной таблицы в базе данных — хранится внутри
    /// JSON-строки сборки.
    /// </summary>
    public class BuildComponent
    {
        /// <summary>
        /// Идентификатор товара-компонента в таблице Products.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Название компонента (например, «Ryzen 5 7500F»).
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Цена компонента в рублях на момент создания сборки.
        /// </summary>
        public decimal Price { get; set; }
    }
}