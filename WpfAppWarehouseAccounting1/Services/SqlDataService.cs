using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using WpfAppWarehouseAccounting1.Data;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Services
{
    /// <summary>
    /// Сервис доступа к данным, хранящимся в базе данных PostgreSQL,
    /// через Entity Framework Core.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Является основным сервисом хранения данных программы «Складской учёт ПК».
    /// Пришёл на смену файловому сервису <see cref="DataService"/>,
    /// который использовал JSON-файлы.
    /// </para>
    /// <para>
    /// Все методы работают через <see cref="WarehouseDbContext"/>,
    /// который создаётся заново при каждом вызове (паттерн <c>using var context</c>).
    /// Это гарантирует, что каждый запрос получает свежие данные из БД
    /// и не возникает конфликтов отслеживания сущностей EF Core.
    /// </para>
    /// <para>
    /// Методы сохранения (<c>Save*</c>) реализуют стратегию «полной синхронизации»:
    /// <list type="bullet">
    ///   <item><description>Существующие записи обновляются по первичному ключу (Id)</description></item>
    ///   <item><description>Новые записи добавляются</description></item>
    ///   <item><description>Записи, отсутствующие во входной коллекции, удаляются из БД</description></item>
    /// </list>
    /// Это гарантирует, что состояние БД всегда точно отражает состояние коллекции в памяти.
    /// </para>
    /// <para>
    /// Все методы сохранения обёрнуты в блок <c>try/catch</c>.
    /// При возникновении ошибки показывается диалоговое окно с текстом исключения
    /// через метод <see cref="ShowError"/>.
    /// </para>
    /// </remarks>
    /// <example>
    /// Использование:
    /// <code>
    /// var service = new SqlDataService();
    /// var products = service.LoadProducts();
    /// products.Add(new Product { Name = "Новый товар", Price = 1000 });
    /// service.SaveProducts(products);
    /// </code>
    /// </example>
    public class SqlDataService
    {
        /// <summary>
        /// Загружает текущие счётчики идентификаторов из таблицы «Settings».
        /// </summary>
        /// <returns>
        /// Кортеж со следующими свободными идентификаторами:
        /// <list type="bullet">
        ///   <item><description><c>NextProductId</c> — следующий ID для нового товара</description></item>
        ///   <item><description><c>NextOperationId</c> — следующий ID для новой операции</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// Если запись в таблице «Settings» отсутствует (например, при первом запуске),
        /// метод автоматически создаёт её со значениями по умолчанию (Id = 1, NextProductId = 1, NextOperationId = 1)
        /// и сохраняет в базу данных.
        /// </remarks>
        public (int NextProductId, int NextOperationId) LoadIds()
        {
            using var context = new WarehouseDbContext();
            var settings = context.Settings.FirstOrDefault();
            if (settings == null)
            {
                settings = new IdSettings { Id = 1, NextProductId = 1, NextOperationId = 1 };
                context.Settings.Add(settings);
                context.SaveChanges();
            }
            return (settings.NextProductId, settings.NextOperationId);
        }

        /// <summary>
        /// Сохраняет обновлённые счётчики идентификаторов в таблицу «Settings».
        /// </summary>
        /// <param name="nextProductId">Следующий свободный ID для нового товара.</param>
        /// <param name="nextOperationId">Следующий свободный ID для новой операции.</param>
        /// <remarks>
        /// Если запись в таблице отсутствует, создаёт новую с Id = 1.
        /// В противном случае обновляет поля существующей записи.
        /// </remarks>
        /// <exception cref="Exception">
        /// При ошибке сохранения показывается диалоговое окно через <see cref="ShowError"/>.
        /// </exception>
        public void SaveIds(int nextProductId, int nextOperationId)
        {
            try
            {
                using var context = new WarehouseDbContext();
                var settings = context.Settings.FirstOrDefault();
                if (settings == null)
                {
                    settings = new IdSettings { Id = 1 };
                    context.Settings.Add(settings);
                }
                settings.NextProductId = nextProductId;
                settings.NextOperationId = nextOperationId;
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveIds", ex);
            }
        }

        /// <summary>
        /// Загружает все товары из таблицы «Products».
        /// </summary>
        /// <returns>
        /// Коллекция товаров, обёрнутая в <see cref="ObservableCollection{T}"/>
        /// для поддержки WPF Data Binding.
        /// </returns>
        /// <remarks>
        /// Возвращает пустую коллекцию, если таблица пуста.
        /// Порядок записей не гарантируется (зависит от порядка вставки в БД).
        /// </remarks>
        public ObservableCollection<Product> LoadProducts()
        {
            using var context = new WarehouseDbContext();
            return new ObservableCollection<Product>(context.Products.ToList());
        }

        /// <summary>
        /// Сохраняет список товаров в таблицу «Products» с полной синхронизацией.
        /// </summary>
        /// <param name="products">
        /// Актуальный список товаров, который должен оказаться в базе данных
        /// после выполнения метода.
        /// </param>
        /// <remarks>
        /// <para>
        /// Алгоритм работы:
        /// <list type="number">
        ///   <item>Загружает все существующие товары из БД</item>
        ///   <item>Для каждого товара из входной коллекции:
        ///       <list type="bullet">
        ///         <item><description>Если товар с таким Id существует — обновляет его поля и помечает как изменённый
        ///             через <c>EntityState.Modified</c></description></item>
        ///         <item><description>Если товара нет — создаёт новый объект <see cref="Product"/> и добавляет в контекст</description></item>
        ///       </list>
        ///   </item>
        ///   <item>Удаляет из БД все товары, которые отсутствуют во входной коллекции</item>
        ///   <item>Вызывает <c>SaveChanges()</c> для применения всех изменений одной транзакцией</item>
        /// </list>
        /// </para>
        /// <para>
        /// ⚠️ Важно: новые объекты создаются через <c>new Product {...}</c>,
        /// а не добавляются напрямую из входной коллекции. Это предотвращает
        /// конфликт отслеживания сущностей EF Core, если объекты уже были
        /// привязаны к другому контексту.
        /// </para>
        /// </remarks>
        /// <exception cref="Exception">
        /// При ошибке сохранения показывается диалоговое окно через <see cref="ShowError"/>.
        /// </exception>
        public void SaveProducts(ObservableCollection<Product> products)
        {
            try
            {
                using var context = new WarehouseDbContext();
                var existingProducts = context.Products.ToList();

                foreach (var product in products)
                {
                    var existing = existingProducts.FirstOrDefault(p => p.Id == product.Id);

                    if (existing != null)
                    {
                        existing.Name = product.Name;
                        existing.Category = product.Category;
                        existing.Price = product.Price;
                        existing.MinStock = product.MinStock;
                        existing.CurrentStock = product.CurrentStock;

                        context.Entry(existing).State = EntityState.Modified;
                    }
                    else
                    {
                        context.Products.Add(new Product
                        {
                            Id = product.Id,
                            Name = product.Name,
                            Category = product.Category,
                            Price = product.Price,
                            MinStock = product.MinStock,
                            CurrentStock = product.CurrentStock
                        });
                    }
                }
                foreach (var existing in existingProducts)
                {
                    if (!products.Any(p => p.Id == existing.Id))
                    {
                        context.Products.Remove(existing);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveProducts", ex);
            }
        }

        /// <summary>
        /// Загружает все операции из таблицы «Operations», отсортированные по дате.
        /// </summary>
        /// <returns>
        /// Коллекция операций, отсортированная по возрастанию даты
        /// (от самых старых к самым новым).
        /// </returns>
        /// <remarks>
        /// Сортировка по дате важна для корректного отображения истории операций
        /// в интерфейсе и для правильной работы метода отмены последней операции.
        /// </remarks>
        public ObservableCollection<Operation> LoadOperations()
        {
            using var context = new WarehouseDbContext();
            return new ObservableCollection<Operation>(context.Operations.OrderBy(o => o.Date).ToList());
        }

        /// <summary>
        /// Сохраняет список операций в таблицу «Operations» с полной синхронизацией.
        /// </summary>
        /// <param name="operations">
        /// Актуальный список операций, который должен оказаться в базе данных.
        /// </param>
        /// <remarks>
        /// Алгоритм аналогичен <see cref="SaveProducts"/>:
        /// существующие операции обновляются, новые добавляются,
        /// отсутствующие — удаляются.
        /// <para>
        /// В отличие от <see cref="SaveProducts"/>, здесь объекты операций
        /// добавляются в контекст напрямую (без создания копии через <c>new</c>),
        /// так как они обычно не были привязаны к другому контексту.
        /// </para>
        /// </remarks>
        /// <exception cref="Exception">
        /// При ошибке сохранения показывается диалоговое окно через <see cref="ShowError"/>.
        /// </exception>
        public void SaveOperations(ObservableCollection<Operation> operations)
        {
            try
            {
                using var context = new WarehouseDbContext();
                var existingOps = context.Operations.ToList();

                foreach (var op in operations)
                {
                    var existing = existingOps.FirstOrDefault(o => o.Id == op.Id);

                    if (existing != null)
                    {
                        existing.ProductId = op.ProductId;
                        existing.ProductName = op.ProductName;
                        existing.Type = op.Type;
                        existing.Quantity = op.Quantity;
                        existing.Date = op.Date;
                        existing.Comment = op.Comment;
                    }
                    else
                    {
                        context.Operations.Add(op);
                    }
                }

                foreach (var existing in existingOps)
                {
                    if (!operations.Any(o => o.Id == existing.Id))
                    {
                        context.Operations.Remove(existing);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveOperations", ex);
            }
        }

        /// <summary>
        /// Загружает все категории из таблицы «Categories».
        /// </summary>
        /// <returns>
        /// Коллекция категорий, обёрнутая в <see cref="ObservableCollection{T}"/>.
        /// </returns>
        /// <remarks>
        /// Используется для заполнения выпадающего списка категорий
        /// в диалогах добавления/редактирования товара и в фильтре главного окна.
        /// </remarks>
        public ObservableCollection<Category> LoadCategories()
        {
            using var context = new WarehouseDbContext();
            return new ObservableCollection<Category>(context.Categories.ToList());
        }

        /// <summary>
        /// Сохраняет список категорий в таблицу «Categories» с полной синхронизацией.
        /// </summary>
        /// <param name="categories">
        /// Актуальный список категорий, который должен оказаться в базе данных.
        /// </param>
        /// <remarks>
        /// ⚠️ Перед удалением категории из БД рекомендуется проверить,
        /// нет ли товаров, использующих эту категорию, чтобы не потерять данные.
        /// Проверка выполняется на уровне ViewModel, а не в этом сервисе.
        /// </remarks>
        /// <exception cref="Exception">
        /// При ошибке сохранения показывается диалоговое окно через <see cref="ShowError"/>.
        /// </exception>
        public void SaveCategories(ObservableCollection<Category> categories)
        {
            try
            {
                using var context = new WarehouseDbContext();

                var existingCats = context.Categories.ToList();

                foreach (var cat in categories)
                {
                    var existing = existingCats.FirstOrDefault(c => c.Id == cat.Id);

                    if (existing != null)
                    {
                        existing.Name = cat.Name;
                    }
                    else
                    {
                        context.Categories.Add(cat);
                    }
                }

                foreach (var existing in existingCats)
                {
                    if (!categories.Any(c => c.Id == existing.Id))
                    {
                        context.Categories.Remove(existing);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveCategories", ex);
            }
        }

        /// <summary>
        /// Загружает все сохранённые сборки ПК из таблицы «Builds».
        /// </summary>
        /// <returns>
        /// Коллекция сборок, обёрнутая в <see cref="ObservableCollection{T}"/>.
        /// </returns>
        /// <remarks>
        /// Поле <see cref="PcBuild.ComponentsJson"/> загружается как строка.
        /// Для получения словаря компонентов нужно вызвать метод
        /// <see cref="PcBuild.DeserializeComponents"/> на каждом объекте.
        /// </remarks>
        public ObservableCollection<PcBuild> LoadBuilds()
        {
            using var context = new WarehouseDbContext();
            return new ObservableCollection<PcBuild>(context.Builds.ToList());
        }

        /// <summary>
        /// Сохраняет список сборок ПК в таблицу «Builds» с полной синхронизацией.
        /// </summary>
        /// <param name="builds">
        /// Актуальный список сборок, который должен оказаться в базе данных.
        /// </param>
        /// <remarks>
        /// Сохраняются все поля сборки, включая <see cref="PcBuild.ComponentsJson"/>.
        /// Словарь <see cref="PcBuild.Components"/> не сохраняется напрямую,
        /// так как помечен атрибутом <c>[NotMapped]</c> — перед сохранением
        /// необходимо вызвать <see cref="PcBuild.SerializeComponents"/>.
        /// </remarks>
        /// <exception cref="Exception">
        /// При ошибке сохранения показывается диалоговое окно через <see cref="ShowError"/>.
        /// </exception>
        public void SaveBuilds(ObservableCollection<PcBuild> builds)
        {
            try
            {
                using var context = new WarehouseDbContext();

                var existingBuilds = context.Builds.ToList();

                foreach (var build in builds)
                {
                    var existing = existingBuilds.FirstOrDefault(b => b.Id == build.Id);

                    if (existing != null)
                    {
                        existing.Name = build.Name;
                        existing.CreatedDate = build.CreatedDate;
                        existing.TotalPrice = build.TotalPrice;
                        existing.ClientPrice = build.ClientPrice;
                        existing.ComponentsJson = build.ComponentsJson;
                    }
                    else
                    {
                        context.Builds.Add(build);
                    }
                }

                foreach (var existing in existingBuilds)
                {
                    if (!builds.Any(b => b.Id == existing.Id))
                    {
                        context.Builds.Remove(existing);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveBuilds", ex);
            }
        }

        /// <summary>
        /// Сохраняет или обновляет одну сборку ПК.
        /// </summary>
        /// <param name="newBuild">
        /// Объект сборки для сохранения.
        /// Если <see cref="PcBuild.Id"/> равен 0 — создаётся новая сборка
        /// с автоматически назначенным идентификатором (Max(Id) + 1).
        /// Если Id > 0 — обновляется существующая сборка с таким же Id.
        /// </param>
        /// <remarks>
        /// Метод используется при сохранении сборки из диалога конфигуратора.
        /// В отличие от <see cref="SaveBuilds"/>, работает с одной записью
        /// и не удаляет другие сборки из БД.
        /// <para>
        /// Для обновления существующей записи используется метод
        /// <c>CurrentValues.SetValues()</c>, который копирует все значения
        /// из нового объекта в отслеживаемую сущность контекста.
        /// </para>
        /// </remarks>
        /// <exception cref="Exception">
        /// При ошибке сохранения показывается диалоговое окно через <see cref="ShowError"/>.
        /// </exception>
        public void SaveBuild(PcBuild newBuild)
        {
            try
            {
                using var context = new WarehouseDbContext();
                if (newBuild.Id == 0)
                {
                    var maxId = context.Builds.Count() > 0 ? context.Builds.Max(b => b.Id) : 0;
                    newBuild.Id = maxId + 1;
                    context.Builds.Add(newBuild);
                }
                else
                {
                    var existing = context.Builds.FirstOrDefault(b => b.Id == newBuild.Id);
                    if (existing != null)
                    {
                        context.Entry(existing).CurrentValues.SetValues(newBuild);
                    }
                    else
                    {
                        context.Builds.Add(newBuild);
                    }
                }
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveBuild", ex);
            }
        }

        /// <summary>
        /// Удаляет сборку ПК из таблицы «Builds» по идентификатору.
        /// </summary>
        /// <param name="buildId">Идентификатор сборки для удаления.</param>
        /// <remarks>
        /// Если сборка с указанным Id не найдена — метод завершается без ошибок
        /// и без вызова <c>SaveChanges()</c>.
        /// </remarks>
        /// <exception cref="Exception">
        /// При ошибке удаления показывается диалоговое окно через <see cref="ShowError"/>.
        /// </exception>
        public void DeleteBuild(int buildId)
        {
            try
            {
                using var context = new WarehouseDbContext();
                var build = context.Builds.FirstOrDefault(b => b.Id == buildId);
                if (build != null)
                {
                    context.Builds.Remove(build);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                ShowError("DeleteBuild", ex);
            }
        }

        /// <summary>
        /// Отображает диалоговое окно с подробной информацией об ошибке сохранения.
        /// </summary>
        /// <param name="methodName">
        /// Имя метода, в котором произошла ошибка
        /// (используется для заголовка сообщения).
        /// </param>
        /// <param name="ex">
        /// Объект исключения, содержащее информацию об ошибке.
        /// </param>
        /// <remarks>
        /// <para>
        /// Метод извлекает до трёх уровней вложенности исключений:
        /// <list type="bullet">
        ///   <item><description><see cref="Exception.Message"/> — основное сообщение</description></item>
        ///   <item><description><see cref="Exception.InnerException"/> — внутренняя ошибка (часто содержит сообщение от Npgsql/EF Core)</description></item>
        ///   <item><description><c>InnerException.InnerException</c> — детали на уровне драйвера PostgreSQL</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Это особенно важно при работе с PostgreSQL, где реальный текст ошибки
        /// (например, о несовместимости типов или нарушении ограничений)
        /// часто находится во вложенном исключении.
        /// </para>
        /// <para>
        /// Пример типичного сообщения:
        /// <code>
        /// Ошибка в SaveOperations:
        /// An error occurred while saving the entity changes.
        ///
        /// Внутренняя ошибка:
        /// Cannot write DateTime with Kind=Local to PostgreSQL type
        /// 'timestamp with time zone', only UTC is supported.
        /// </code>
        /// </para>
        /// </remarks>
        private void ShowError(string methodName, Exception ex)
        {
            string errorMsg = $"Ошибка в {methodName}:\n{ex.Message}\n\n";

            if (ex.InnerException != null)
            {
                errorMsg += $"Внутренняя ошибка:\n{ex.InnerException.Message}\n\n";

                if (ex.InnerException.InnerException != null)
                {
                    errorMsg += $"Детали:\n{ex.InnerException.InnerException.Message}\n";
                }
            }

            MessageBox.Show(errorMsg, "Ошибка сохранения",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}