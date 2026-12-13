using Microsoft.EntityFrameworkCore;
using WpfAppWarehouseAccounting1.Models;
using WpfAppWarehouseAccounting1.Services;

namespace WpfAppWarehouseAccounting1.Data
{
    /// <summary>
    /// Контекст базы данных «Складской учёт ПК».
    /// Реализует доступ к PostgreSQL через Entity Framework Core.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Контекст управляет пятью таблицами базы данных:
    /// <list type="bullet">
    ///   <item><description><see cref="Products"/> — товары на складе</description></item>
    ///   <item><description><see cref="Operations"/> — операции прихода и расхода</description></item>
    ///   <item><description><see cref="Categories"/> — категории товаров</description></item>
    ///   <item><description><see cref="Builds"/> — сохранённые сборки ПК</description></item>
    ///   <item><description><see cref="Settings"/> — счётчики идентификаторов</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Строка подключения задаётся в методе <see cref="OnConfiguring"/>.
    /// Для промышленной эксплуатации рекомендуется вынести её
    /// в файл конфигурации (appsettings.json) или переменные окружения,
    /// чтобы не хранить пароль в исходном коде.
    /// </para>
    /// <para>
    /// Маппинг сущностей на таблицы настраивается в методе
    /// <see cref="OnModelCreating"/>: задаются первичные ключи,
    /// ограничения на длину строк и типы колонок (decimal(18,2) для денежных значений).
    /// </para>
    /// </remarks>
    /// <example>
    /// Использование:
    /// <code>
    /// using var context = new WarehouseDbContext();
    /// var products = context.Products.ToList();
    /// </code>
    /// </example>
    public class WarehouseDbContext : DbContext
    {
        /// <summary>
        /// Таблица товаров. Соответствует модели <see cref="Product"/>.
        /// </summary>
        public DbSet<Product> Products { get; set; }

        /// <summary>
        /// Таблица операций прихода и расхода. Соответствует модели <see cref="Operation"/>.
        /// </summary>
        public DbSet<Operation> Operations { get; set; }

        /// <summary>
        /// Таблица категорий товаров. Соответствует модели <see cref="Category"/>.
        /// </summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// Таблица сохранённых сборок ПК. Соответствует модели <see cref="PcBuild"/>.
        /// </summary>
        public DbSet<PcBuild> Builds { get; set; }

        /// <summary>
        /// Таблица настроек (счётчики идентификаторов).
        /// Соответствует модели <see cref="IdSettings"/>.
        /// Содержит единственную запись с Id = 1.
        /// </summary>
        public DbSet<IdSettings> Settings { get; set; }

        /// <summary>
        /// Настраивает параметры подключения к базе данных PostgreSQL.
        /// </summary>
        /// <param name="optionsBuilder">
        /// Построитель параметров контекста, предоставляемый Entity Framework Core.
        /// </param>
        /// <remarks>
        /// <para>
        /// Строка подключения содержит следующие параметры:
        /// <list type="bullet">
        ///   <item><description><c>Host=localhost</c> — сервер БД на локальной машине</description></item>
        ///   <item><description><c>Port=5432</c> — стандартный порт PostgreSQL</description></item>
        ///   <item><description><c>Database=warehouse_pc</c> — имя базы данных</description></item>
        ///   <item><description><c>Username=postgres</c> — пользователь БД</description></item>
        ///   <item><description><c>Password=0000</c> — пароль пользователя</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// ⚠️ <b>Внимание:</b> пароль хранится в исходном коде.
        /// Для продакшн-окружения рекомендуется использовать
        /// <c>User Secrets</c> или переменные окружения.
        /// </para>
        /// </remarks>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=warehouse_pc;Username=postgres;Password=0000");
        }

        /// <summary>
        /// Настраивает маппинг моделей на таблицы базы данных
        /// с помощью Fluent API Entity Framework Core.
        /// </summary>
        /// <param name="modelBuilder">
        /// Построитель модели, предоставляемый EF Core для настройки сущностей.
        /// </param>
        /// <remarks>
        /// Для каждой сущности задаются:
        /// <list type="bullet">
        ///   <item><description>Первичный ключ (<c>HasKey</c>)</description></item>
        ///   <item><description>Ограничения на обязательность и длину строковых полей</description></item>
        ///   <item><description>Типы колонок для числовых полей (<c>decimal(18,2)</c>)</description></item>
        /// </list>
        /// <para>
        /// Миграции для применения этих настроек к реальной базе данных
        /// создаются командой <c>Add-Migration</c> в Package Manager Console.
        /// </para>
        /// </remarks>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ==========================================
            // Конфигурация сущности Product (Товар)
            // ==========================================
            modelBuilder.Entity<Product>(entity =>
            {
                /// <summary>
                /// Первичный ключ таблицы Products — поле Id.
                /// </summary>
                entity.HasKey(e => e.Id);

                /// <summary>
                /// Название товара: обязательное поле, максимум 250 символов.
                /// </summary>
                entity.Property(e => e.Name).IsRequired().HasMaxLength(250);

                /// <summary>
                /// Категория товара: максимум 100 символов.
                /// </summary>
                entity.Property(e => e.Category).HasMaxLength(100);

                /// <summary>
                /// Цена товара: тип numeric(18,2) — до 18 цифр, 2 после запятой.
                /// </summary>
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");

                /// <summary>
                /// Минимальный остаток: тип numeric(18,2).
                /// </summary>
                entity.Property(e => e.MinStock).HasColumnType("decimal(18,2)");

                /// <summary>
                /// Текущий остаток: тип numeric(18,2).
                /// </summary>
                entity.Property(e => e.CurrentStock).HasColumnType("decimal(18,2)");
            });

            // ==========================================
            // Конфигурация сущности Operation (Операция)
            // ==========================================
            modelBuilder.Entity<Operation>(entity =>
            {
                /// <summary>
                /// Первичный ключ таблицы Operations — поле Id.
                /// </summary>
                entity.HasKey(e => e.Id);

                /// <summary>
                /// Название товара на момент операции: максимум 250 символов.
                /// </summary>
                entity.Property(e => e.ProductName).HasMaxLength(250);

                /// <summary>
                /// Комментарий к операции: максимум 500 символов.
                /// </summary>
                entity.Property(e => e.Comment).HasMaxLength(500);
            });

            // ==========================================
            // Конфигурация сущности Category (Категория)
            // ==========================================
            modelBuilder.Entity<Category>(entity =>
            {
                /// <summary>
                /// Первичный ключ таблицы Categories — поле Id.
                /// </summary>
                entity.HasKey(e => e.Id);

                /// <summary>
                /// Название категории: обязательное поле, максимум 100 символов.
                /// </summary>
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            // ==========================================
            // Конфигурация сущности PcBuild (Сборка ПК)
            // ==========================================
            modelBuilder.Entity<PcBuild>(entity =>
            {
                /// <summary>
                /// Первичный ключ таблицы Builds — поле Id.
                /// </summary>
                entity.HasKey(e => e.Id);

                /// <summary>
                /// Название сборки: обязательное поле, максимум 250 символов.
                /// </summary>
                entity.Property(e => e.Name).IsRequired().HasMaxLength(250);

                /// <summary>
                /// Себестоимость сборки: тип numeric(18,2).
                /// </summary>
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");

                /// <summary>
                /// Цена для клиента: тип numeric(18,2).
                /// </summary>
                entity.Property(e => e.ClientPrice).HasColumnType("decimal(18,2)");
            });

            // ==========================================
            // Конфигурация сущности IdSettings (Настройки)
            // ==========================================
            modelBuilder.Entity<IdSettings>(entity =>
            {
                /// <summary>
                /// Первичный ключ таблицы Settings — поле Id (всегда равен 1).
                /// </summary>
                entity.HasKey(e => e.Id);
            });
        }
    }
}