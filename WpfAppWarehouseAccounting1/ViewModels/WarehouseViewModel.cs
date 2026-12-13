using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WpfAppWarehouseAccounting1.Models;
using WpfAppWarehouseAccounting1.Services;
using WpfAppWarehouseAccounting1.Views.Dialogs;
using WpfAppWarehouseAccounting1.Views.Windows;

namespace WpfAppWarehouseAccounting1.ViewModels
{
    /// <summary>
    /// Основная ViewModel главного окна приложения «Складской учёт ПК».
    /// Реализует паттерн MVVM и управляет всей бизнес-логикой программы.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Отвечает за:
    /// <list type="bullet">
    ///   <item><description>Загрузку и сохранение данных через <see cref="SqlDataService"/></description></item>
    ///   <item><description>Управление коллекциями товаров, операций, категорий и сборок</description></item>
    ///   <item><description>Фильтрацию и поиск товаров по названию, категории, цене и остатку</description></item>
    ///   <item><description>Пересчёт текущих остатков на основе истории операций</description></item>
    ///   <item><description>Открытие диалоговых окон (добавление/редактирование товара, операции, категории, конфигуратор)</description></item>
    ///   <item><description>Управление счётчиками идентификаторов (<see cref="NextProductId"/>, <see cref="NextOperationId"/>)</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Реализует интерфейс <see cref="INotifyPropertyChanged"/> для автоматического обновления
    /// пользовательского интерфейса при изменении свойств.
    /// </para>
    /// </remarks>
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Сервис доступа к данным PostgreSQL.
        /// Используется для загрузки и сохранения всех сущностей.
        /// </summary>
        private readonly SqlDataService _dataService = new SqlDataService();

        /// <summary>
        /// Коллекция всех товаров на складе.
        /// </summary>
        private ObservableCollection<Product> _products = new();

        /// <summary>
        /// Коллекция всех операций прихода и расхода.
        /// </summary>
        private ObservableCollection<Operation> _operations = new();

        /// <summary>
        /// Коллекция всех категорий товаров.
        /// </summary>
        private ObservableCollection<Category> _categories = new();

        /// <summary>
        /// Расширенная коллекция категорий для фильтра, включающая пункт «— Все категории —».
        /// </summary>
        private ObservableCollection<Category> _categoryFilterItems = new();

        /// <summary>
        /// Отфильтрованная коллекция товаров, отображаемая в главном DataGrid.
        /// </summary>
        private ObservableCollection<Product> _filteredProducts = new();

        /// <summary>
        /// Коллекция товаров, требующих заказа (CurrentStock &lt; MinStock).
        /// </summary>
        private ObservableCollection<Product> _productsToOrder = new();

        /// <summary>
        /// Коллекция сохранённых сборок ПК.
        /// </summary>
        private ObservableCollection<PcBuild> _savedBuilds = new();

        /// <summary>
        /// Текст поиска по названию товара.
        /// </summary>
        private string _searchText = "";

        /// <summary>
        /// Выбранная категория в фильтре.
        /// </summary>
        private Category _selectedCategoryFilter;

        /// <summary>
        /// Минимальная цена в фильтре (строка для привязки к TextBox).
        /// </summary>
        private string _minPriceFilter = "";

        /// <summary>
        /// Максимальная цена в фильтре (строка для привязки к TextBox).
        /// </summary>
        private string _maxPriceFilter = "";

        /// <summary>
        /// Флаг показа только товаров с критическим остатком.
        /// </summary>
        private bool _showLowStockOnly;

        /// <summary>
        /// Выбранный товар в главном DataGrid.
        /// </summary>
        private Product _selectedProduct;

        /// <summary>
        /// Счётчик следующего свободного идентификатора товара.
        /// </summary>
        private int _nextProductId = 1;

        /// <summary>
        /// Счётчик следующего свободного идентификатора операции.
        /// </summary>
        private int _nextOperationId = 1;

        /// <summary>
        /// Следующий свободный идентификатор для нового товара.
        /// Используется в UI для отображения и в логике добавления.
        /// </summary>
        public int NextProductId => _nextProductId;

        /// <summary>
        /// Следующий свободный идентификатор для новой операции.
        /// </summary>
        public int NextOperationId => _nextOperationId;

        /// <summary>
        /// Инициализирует ViewModel: загружает данные из БД,
        /// обновляет фильтр категорий и применяет фильтры к списку товаров.
        /// </summary>
        /// <remarks>
        /// Вызывается автоматически при создании ViewModel (обычно в конструкторе MainWindow).
        /// Порядок инициализации:
        /// <list type="number">
        ///   <item><see cref="LoadData"/> — загрузка товаров, операций, категорий и счётчиков ID</item>
        ///   <item><see cref="UpdateCategoryFilter"/> — формирование списка категорий для ComboBox фильтра</item>
        ///   <item><see cref="RefreshAll"/> — пересчёт остатков и применение фильтров</item>
        /// </list>
        /// </remarks>
        public WarehouseViewModel()
        {
            LoadData();
            UpdateCategoryFilter();
            RefreshAll();
        }

        /// <summary>
        /// Коллекция всех товаров на складе.
        /// Привязывается к DataGrid и используется для операций добавления/удаления.
        /// </summary>
        public ObservableCollection<Product> Products
        {
            get => _products;
            set { _products = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Коллекция всех операций прихода и расхода.
        /// Привязывается к DataGrid «История операций».
        /// </summary>
        public ObservableCollection<Operation> Operations
        {
            get => _operations;
            set { _operations = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Коллекция всех категорий товаров.
        /// При изменении автоматически обновляет фильтр категорий.
        /// </summary>
        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged();
                UpdateCategoryFilter();
            }
        }

        /// <summary>
        /// Расширенный список категорий для ComboBox фильтра,
        /// включающий пункт «— Все категории —» (Id = 0).
        /// </summary>
        public ObservableCollection<Category> CategoryFilterItems
        {
            get => _categoryFilterItems;
            set { _categoryFilterItems = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Отфильтрованная коллекция товаров, отображаемая в главном DataGrid.
        /// Формируется методом <see cref="UpdateFilteredProducts"/>.
        /// </summary>
        public ObservableCollection<Product> FilteredProducts
        {
            get => _filteredProducts;
            set { _filteredProducts = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Коллекция товаров, у которых текущий остаток меньше минимального.
        /// Используется для формирования списка «К заказу».
        /// </summary>
        public ObservableCollection<Product> ProductsToOrder
        {
            get => _productsToOrder;
            set { _productsToOrder = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Коллекция сохранённых сборок ПК.
        /// </summary>
        public ObservableCollection<PcBuild> SavedBuilds
        {
            get => _savedBuilds;
            set { _savedBuilds = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Текст поиска по названию товара.
        /// При изменении автоматически вызывает <see cref="UpdateFilteredProducts"/>.
        /// Поиск регистронезависимый.
        /// </summary>
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); UpdateFilteredProducts(); }
        }

        /// <summary>
        /// Минимальная цена в фильтре (строка).
        /// При изменении автоматически вызывает <see cref="UpdateFilteredProducts"/>.
        /// Пустая строка означает отсутствие ограничения.
        /// </summary>
        public string MinPriceFilter
        {
            get => _minPriceFilter;
            set { _minPriceFilter = value; OnPropertyChanged(); UpdateFilteredProducts(); }
        }

        /// <summary>
        /// Максимальная цена в фильтре (строка).
        /// При изменении автоматически вызывает <see cref="UpdateFilteredProducts"/>.
        /// Пустая строка означает отсутствие ограничения.
        /// </summary>
        public string MaxPriceFilter
        {
            get => _maxPriceFilter;
            set { _maxPriceFilter = value; OnPropertyChanged(); UpdateFilteredProducts(); }
        }

        /// <summary>
        /// Флаг показа только товаров с критическим остатком (CurrentStock &lt; MinStock).
        /// При изменении автоматически вызывает <see cref="UpdateFilteredProducts"/>.
        /// </summary>
        public bool ShowLowStockOnly
        {
            get => _showLowStockOnly;
            set { _showLowStockOnly = value; OnPropertyChanged(); UpdateFilteredProducts(); }
        }

        /// <summary>
        /// Выбранный товар в главном DataGrid.
        /// Используется командами редактирования, удаления и добавления операций.
        /// </summary>
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Выбранная категория в ComboBox фильтра.
        /// При изменении автоматически вызывает <see cref="UpdateFilteredProducts"/>.
        /// Значение с Id = 0 означает «Все категории».
        /// </summary>
        public Category SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set
            {
                _selectedCategoryFilter = value;
                OnPropertyChanged();
                UpdateFilteredProducts();
            }
        }

        /// <summary>
        /// Общая стоимость склада — сумма TotalValue всех товаров.
        /// Пересчитывается в методе <see cref="RecalculateStock"/>.
        /// </summary>
        private decimal _totalWarehouseValue;

        /// <summary>
        /// Общая стоимость склада — сумма TotalValue всех товаров.
        /// Пересчитывается в методе <see cref="RecalculateStock"/>.
        /// </summary>
        public decimal TotalWarehouseValue
        {
            get => _totalWarehouseValue;
            set { _totalWarehouseValue = value; OnPropertyChanged(); }
        }

        // ==========================================
        // КОМАНДЫ (ICommand)
        // ==========================================

        /// <summary>
        /// Команда добавления нового товара. Открывает диалог <see cref="ProductDialog"/>.
        /// </summary>
        public ICommand AddProductCommand => new RelayCommand(_ => AddProduct());

        /// <summary>
        /// Команда редактирования выбранного товара. Открывает диалог <see cref="ProductDialog"/>.
        /// </summary>
        public ICommand EditProductCommand => new RelayCommand(_ => EditProduct());

        /// <summary>
        /// Команда удаления выбранного товара и всех связанных операций.
        /// </summary>
        public ICommand DeleteProductCommand => new RelayCommand(_ => DeleteProduct());

        /// <summary>
        /// Команда добавления операции (прихода или расхода).
        /// Параметр команды — строка «Incoming» или «Outgoing».
        /// </summary>
        public ICommand AddOperationCommand => new RelayCommand(p => AddOperation(p?.ToString()));

        /// <summary>
        /// Команда отмены последней операции.
        /// </summary>
        public ICommand UndoOperationCommand => new RelayCommand(_ => UndoLastOperation());

        /// <summary>
        /// Команда открытия диалога управления категориями.
        /// </summary>
        public ICommand ManageCategoriesCommand => new RelayCommand(_ => ManageCategories());

        /// <summary>
        /// Команда сброса всех фильтров (поиск, категория, цена, критический остаток).
        /// </summary>
        public ICommand ClearFiltersCommand => new RelayCommand(_ => ClearFilters());

        /// <summary>
        /// Команда открытия конфигуратора сборки ПК.
        /// </summary>
        public ICommand ConfiguratorCommand => new RelayCommand(_ => OpenConfigurator());

        /// <summary>
        /// Команда открытия окна просмотра сохранённых сборок.
        /// </summary>
        public ICommand ViewBuildsCommand => new RelayCommand(_ => ViewSavedBuilds());

        /// <summary>
        /// Команда загрузки сборки на склад как единого товара.
        /// Параметр — название сборки.
        /// </summary>
        public ICommand LoadBuildCommand => new RelayCommand(p => LoadBuild(p?.ToString()));

        /// <summary>
        /// Команда добавления операции прихода (горячая клавиша Ctrl+I).
        /// </summary>
        public ICommand IncomingCommand { get; }

        /// <summary>
        /// Команда добавления операции расхода (горячая клавиша Ctrl+O).
        /// </summary>
        public ICommand OutgoingCommand { get; }

        /// <summary>
        /// Команда отмены последней операции (горячая клавиша Ctrl+Z).
        /// </summary>
        public ICommand UndoCommand { get; }

        /// <summary>
        /// Команда установки фокуса на поле поиска (горячая клавиша Ctrl+F).
        /// </summary>
        public ICommand FocusSearchCommand { get; }

        /// <summary>
        /// Команда обновления данных из БД (горячая клавиша F5).
        /// </summary>
        public ICommand RefreshCommand { get; }

        /// <summary>
        /// Команда очистки поля поиска (горячая клавиша Escape).
        /// </summary>
        public ICommand ClearSearchCommand { get; }

        // ==========================================
        // СЧЁТЧИКИ ИДЕНТИФИКАТОРОВ
        // ==========================================

        /// <summary>
        /// Возвращает следующий свободный идентификатор товара и инкрементирует счётчик.
        /// </summary>
        /// <returns>Уникальный ID для нового товара.</returns>
        public int GetNextProductId()
        {
            return _nextProductId++;
        }

        /// <summary>
        /// Возвращает следующий свободный идентификатор операции и инкрементирует счётчик.
        /// </summary>
        /// <returns>Уникальный ID для новой операции.</returns>
        public int GetNextOperationId()
        {
            return _nextOperationId++;
        }

        /// <summary>
        /// Сохраняет текущие значения счётчиков идентификаторов в базу данных.
        /// Вызывается после каждого изменения (добавление товара/операции).
        /// </summary>
        public void SaveIds()
        {
            _dataService.SaveIds(_nextProductId, _nextOperationId);
        }

        // ==========================================
        // ФИЛЬТР КАТЕГОРИЙ
        // ==========================================

        /// <summary>
        /// Формирует расширенный список категорий для ComboBox фильтра,
        /// добавляя в начало пункт «— Все категории —» (Id = 0).
        /// </summary>
        /// <remarks>
        /// Если текущая выбранная категория отсутствует в новом списке
        /// (например, была удалена), сбрасывает выбор на «Все категории».
        /// </remarks>
        private void UpdateCategoryFilter()
        {
            CategoryFilterItems = new ObservableCollection<Category>();
            CategoryFilterItems.Add(new Category { Id = 0, Name = "— Все категории —" });

            foreach (var cat in Categories)
            {
                CategoryFilterItems.Add(cat);
            }

            if (SelectedCategoryFilter == null || !CategoryFilterItems.Any(c => c.Id == SelectedCategoryFilter.Id))
            {
                SelectedCategoryFilter = CategoryFilterItems[0];
            }
        }

        // ==========================================
        // ОПЕРАЦИИ С ТОВАРАМИ
        // ==========================================

        /// <summary>
        /// Открывает диалог добавления нового товара.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Алгоритм:
        /// <list type="number">
        ///   <item>Создаёт пустой объект <see cref="Product"/> и открывает <see cref="ProductDialog"/></item>
        ///   <item>Если пользователь подтвердил диалог (DialogResult = true):
        ///       <list type="bullet">
        ///         <item><description>Назначает товару новый Id из счётчика <see cref="_nextProductId"/></description></item>
        ///         <item><description>Добавляет товар в коллекцию <see cref="Products"/></description></item>
        ///         <item><description>Вызывает <see cref="RefreshAll"/> для пересчёта остатков и сохранения в БД</description></item>
        ///       </list>
        ///   </item>
        /// </list>
        /// </para>
        /// </remarks>
        private void AddProduct()
        {
            var dlg = new ProductDialog(new Product(), Categories);
            if (dlg.ShowDialog() == true)
            {
                dlg.Result.Id = _nextProductId++;
                Products.Add(dlg.Result);
                RefreshAll();
            }
        }

        /// <summary>
        /// Открывает диалог редактирования выбранного товара.
        /// </summary>
        /// <remarks>
        /// Если товар не выбран — показывает предупреждение.
        /// После успешного редактирования вызывает <see cref="RefreshAll"/>
        /// для обновления интерфейса и сохранения в БД.
        /// </remarks>
        private void EditProduct()
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            var dlg = new ProductDialog(SelectedProduct, Categories);
            if (dlg.ShowDialog() == true)
            {
                RefreshAll();
            }
        }

        /// <summary>
        /// Удаляет выбранный товар и все связанные с ним операции.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Алгоритм:
        /// <list type="number">
        ///   <item>Проверяет, что товар выбран</item>
        ///   <item>Запрашивает подтверждение у пользователя</item>
        ///   <item>Удаляет товар из коллекции <see cref="Products"/></item>
        ///   <item>Находит и удаляет все операции с <c>ProductId</c> удаляемого товара</item>
        ///   <item>Вызывает <see cref="RefreshAll"/> для сохранения изменений в БД</item>
        /// </list>
        /// </para>
        /// <para>
        /// ⚠️ <b>Побочный эффект:</b> история операций по товару теряется безвозвратно.
        /// </para>
        /// </remarks>
        private void DeleteProduct()
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            if (MessageBox.Show($"Удалить \"{SelectedProduct.Name}\"?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Products.Remove(SelectedProduct);
                var ops = Operations.Where(o => o.ProductId == SelectedProduct.Id).ToList();
                foreach (var op in ops) Operations.Remove(op);
                RefreshAll();
            }
        }

        // ==========================================
        // ОПЕРАЦИИ ПРИХОДА/РАСХОДА
        // ==========================================

        /// <summary>
        /// Открывает диалог добавления операции прихода или расхода для выбранного товара.
        /// </summary>
        /// <param name="type">
        /// Тип операции: <c>"Incoming"</c> — приход, <c>"Outgoing"</c> — расход.
        /// Если параметр не передан или не распознан — по умолчанию создаётся расход.
        /// </param>
        /// <remarks>
        /// <para>
        /// Алгоритм:
        /// <list type="number">
        ///   <item>Проверяет, что товар выбран</item>
        ///   <item>Определяет тип операции (<see cref="OperationType.Incoming"/> или <see cref="OperationType.Outgoing"/>)</item>
        ///   <item>Открывает диалог <see cref="OperationDialog"/></item>
        ///   <item>Если пользователь подтвердил:
        ///       <list type="bullet">
        ///         <item><description>Назначает операции новый Id из счётчика <see cref="_nextOperationId"/></description></item>
        ///         <item><description>Устанавливает ProductId и ProductName из выбранного товара</description></item>
        ///         <item><description>Устанавливает дату операции в UTC (<see cref="DateTime.UtcNow"/>)</description></item>
        ///       </list>
        ///   </item>
        /// </list>
        /// </para>
        /// <para>
        /// После добавления операции необходимо вызвать <see cref="RefreshAll"/>
        /// для пересчёта остатков (в текущей реализации это делает MainWindow через обработчик).
        /// </para>
        /// </remarks>
        private void AddOperation(string type)
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            var opType = type == "Incoming" ? OperationType.Incoming : OperationType.Outgoing;
            var dlg = new OperationDialog(SelectedProduct, opType);
            if (dlg.ShowDialog() == true)
            {
                var op = dlg.Result;
                op.Id = _nextOperationId++;
                op.ProductId = SelectedProduct.Id;
                op.ProductName = SelectedProduct.Name;
                op.Date = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Отменяет последнюю операцию (самую свежую по дате).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Алгоритм:
        /// <list type="number">
        ///   <item>Проверяет, что есть хотя бы одна операция</item>
        ///   <item>Берёт последнюю операцию из коллекции <see cref="Operations"/>
        ///       (коллекция отсортирована по дате при загрузке)</item>
        ///   <item>Запрашивает подтверждение у пользователя</item>
        ///   <item>Удаляет операцию из коллекции</item>
        ///   <item>Вызывает <see cref="RefreshAll"/> для пересчёта остатков и сохранения в БД</item>
        /// </list>
        /// </para>
        /// <para>
        /// Фактическая «отмена» происходит за счёт пересчёта остатков:
        /// после удаления операции из коллекции метод <see cref="RecalculateStock"/>
        /// автоматически пересчитает CurrentStock без учёта удалённой операции.
        /// </para>
        /// </remarks>
        private void UndoLastOperation()
        {
            if (Operations.Count == 0)
            {
                MessageBox.Show("Нет операций");
                return;
            }

            var last = Operations.Last();
            if (MessageBox.Show($"Отменить: {last.ProductName} - {last.Type} {last.Quantity}?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Operations.Remove(last);
                RefreshAll();
            }
        }

        // ==========================================
        // КАТЕГОРИИ
        // ==========================================

        /// <summary>
        /// Открывает диалог управления категориями (добавление, редактирование, удаление).
        /// </summary>
        /// <remarks>
        /// После закрытия диалога:
        /// <list type="bullet">
        ///   <item><description>Уведомляет UI об изменении коллекции <see cref="Categories"/></description></item>
        ///   <item><description>Обновляет фильтр категорий (<see cref="UpdateCategoryFilter"/>)</description></item>
        ///   <item><description>Пересчитывает отфильтрованный список (<see cref="UpdateFilteredProducts"/>)</description></item>
        ///   <item><description>Сохраняет изменения в БД (<see cref="SaveData"/>)</description></item>
        /// </list>
        /// </remarks>
        private void ManageCategories()
        {
            var dlg = new CategoryDialog(Categories);
            dlg.ShowDialog();
            OnPropertyChanged(nameof(Categories));
            UpdateCategoryFilter();
            UpdateFilteredProducts();
            SaveData();
        }

        // ==========================================
        // ПЕРЕСЧЁТ И ОБНОВЛЕНИЕ
        // ==========================================

        /// <summary>
        /// Выполняет полное обновление данных: пересчёт остатков, применение фильтров, сохранение в БД.
        /// </summary>
        /// <remarks>
        /// Вызывается после любого изменения данных (добавление/редактирование/удаление товара или операции).
        /// Порядок вызовов:
        /// <list type="number">
        ///   <item><see cref="RecalculateStock"/> — пересчёт CurrentStock и TotalWarehouseValue</item>
        ///   <item><see cref="UpdateFilteredProducts"/> — применение активных фильтров</item>
        ///   <item><see cref="SaveData"/> — сохранение всех коллекций в PostgreSQL</item>
        /// </list>
        /// </remarks>
        public void RefreshAll()
        {
            RecalculateStock();
            UpdateFilteredProducts();
            SaveData();
        }

        /// <summary>
        /// Пересчитывает текущие остатки всех товаров на основе истории операций
        /// и обновляет вспомогательные коллекции.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Для каждого товара:
        /// <list type="bullet">
        ///   <item><description>Суммирует Quantity всех операций типа <see cref="OperationType.Incoming"/></description></item>
        ///   <item><description>Суммирует Quantity всех операций типа <see cref="OperationType.Outgoing"/></description></item>
        ///   <item><description><c>CurrentStock = incoming - outgoing</c></description></item>
        /// </list>
        /// </para>
        /// <para>
        /// После пересчёта:
        /// <list type="bullet">
        ///   <item><description>Формирует коллекцию <see cref="ProductsToOrder"/> из товаров с NeedsOrder = true</description></item>
        ///   <item><description>Пересчитывает <see cref="TotalWarehouseValue"/> как сумму TotalValue всех товаров</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        private void RecalculateStock()
        {
            foreach (var product in Products)
            {
                var incoming = Operations
                    .Where(o => o.ProductId == product.Id && o.Type == OperationType.Incoming)
                    .Sum(o => o.Quantity);

                var outgoing = Operations
                    .Where(o => o.ProductId == product.Id && o.Type == OperationType.Outgoing)
                    .Sum(o => o.Quantity);

                product.CurrentStock = incoming - outgoing;
            }

            ProductsToOrder.Clear();
            foreach (var p in Products.Where(p => p.NeedsOrder))
                ProductsToOrder.Add(p);

            TotalWarehouseValue = Products.Sum(p => p.TotalValue);
        }

        // ==========================================
        // ФИЛЬТРАЦИЯ
        // ==========================================

        /// <summary>
        /// Применяет активные фильтры к коллекции <see cref="Products"/> и формирует
        /// отфильтрованный список <see cref="FilteredProducts"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Фильтры применяются последовательно (цепочкой LINQ):
        /// <list type="number">
        ///   <item><b>Поиск по названию</b> — если <see cref="SearchText"/> не пуст,
        ///       оставляются только товары, чьё название содержит SearchText (регистронезависимо)</item>
        ///   <item><b>По категории</b> — если <see cref="SelectedCategoryFilter"/> не «Все категории» (Id ≠ 0),
        ///       оставляются только товары этой категории</item>
        ///   <item><b>По минимальной цене</b> — если <see cref="MinPriceFilter"/> парсится как decimal,
        ///       оставляются товары с Price ≥ min</item>
        ///   <item><b>По максимальной цене</b> — если <see cref="MaxPriceFilter"/> парсится как decimal,
        ///       оставляются товары с Price ≤ max</item>
        ///   <item><b>По критическому остатку</b> — если <see cref="ShowLowStockOnly"/> = true,
        ///       оставляются только товары с CurrentStock &lt; MinStock</item>
        /// </list>
        /// </para>
        /// <para>
        /// Вызывается автоматически при изменении любого из фильтрующих свойств
        /// (SearchText, SelectedCategoryFilter, MinPriceFilter, MaxPriceFilter, ShowLowStockOnly).
        /// </para>
        /// </remarks>
        private void UpdateFilteredProducts()
        {
            FilteredProducts.Clear();

            var filtered = Products.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
                filtered = filtered.Where(p => p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            if (SelectedCategoryFilter != null && SelectedCategoryFilter.Id != 0)
                filtered = filtered.Where(p => p.Category == SelectedCategoryFilter.Name);

            if (decimal.TryParse(MinPriceFilter, out var min))
                filtered = filtered.Where(p => p.Price >= min);

            if (decimal.TryParse(MaxPriceFilter, out var max))
                filtered = filtered.Where(p => p.Price <= max);

            if (ShowLowStockOnly)
                filtered = filtered.Where(p => p.CurrentStock < p.MinStock);

            foreach (var p in filtered)
                FilteredProducts.Add(p);
        }

        /// <summary>
        /// Сбрасывает все фильтры к значениям по умолчанию.
        /// </summary>
        /// <remarks>
        /// После сброса:
        /// <list type="bullet">
        ///   <item><description>Поиск очищается</description></item>
        ///   <item><description>Выбирается категория «— Все категории —»</description></item>
        ///   <item><description>Диапазон цен очищается</description></item>
        ///   <item><description>Флаг критического остатка снимается</description></item>
        /// </list>
        /// Фильтр применяется автоматически через сеттеры свойств.
        /// </remarks>
        private void ClearFilters()
        {
            SearchText = string.Empty;
            SelectedCategoryFilter = CategoryFilterItems.FirstOrDefault();
            MinPriceFilter = string.Empty;
            MaxPriceFilter = string.Empty;
            ShowLowStockOnly = false;
        }

        // ==========================================
        // СОХРАНЕНИЕ И ЗАГРУЗКА ДАННЫХ
        // ==========================================

        /// <summary>
        /// Сохраняет все коллекции (товары, операции, категории, счётчики ID) в базу данных PostgreSQL.
        /// </summary>
        /// <remarks>
        /// Вызывается после каждого изменения данных.
        /// При ошибке сохранения показывает диалоговое окно с текстом исключения.
        /// </remarks>
        /// <exception cref="Exception">
        /// Любое исключение от <see cref="SqlDataService"/> перехватывается и отображается пользователю.
        /// </exception>
        private void SaveData()
        {
            try
            {
                _dataService.SaveProducts(Products);
                _dataService.SaveOperations(Operations);
                _dataService.SaveCategories(Categories);
                _dataService.SaveIds(_nextProductId, _nextOperationId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Загружает все данные из базы данных PostgreSQL:
        /// счётчики ID, категории, товары, операции.
        /// </summary>
        /// <remarks>
        /// Вызывается в конструкторе ViewModel и при нажатии кнопки «Обновить» (F5).
        /// При ошибке загрузки показывает диалоговое окно с текстом исключения.
        /// </remarks>
        /// <exception cref="Exception">
        /// Любое исключение от <see cref="SqlDataService"/> перехватывается и отображается пользователю.
        /// </exception>
        private void LoadData()
        {
            try
            {
                var ids = _dataService.LoadIds();
                _nextProductId = ids.NextProductId;
                _nextOperationId = ids.NextOperationId;

                Categories = _dataService.LoadCategories();
                Products = _dataService.LoadProducts();
                Operations = _dataService.LoadOperations();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        /// <summary>
        /// Перезагружает данные из базы данных и применяет фильтры.
        /// Вызывается по горячей клавише F5 или кнопке «Обновить».
        /// </summary>
        /// <remarks>
        /// В отличие от <see cref="RefreshAll"/>, не сохраняет данные —
        /// только загружает свежие из БД и обновляет отфильтрованный список.
        /// Используется для синхронизации с изменениями, сделанными извне
        /// (например, через pgAdmin или другим экземпляром программы).
        /// </remarks>
        public void RefreshData()
        {
            LoadData();
            UpdateFilteredProducts();
        }

        // ==========================================
        /// КОНФИГУРАТОР И СБОРКИ ПК
        // ==========================================

        /// <summary>
        /// Открывает окно конфигуратора сборки ПК.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Алгоритм:
        /// <list type="number">
        ///   <item>Открывает диалог <see cref="ConfiguratorWindow"/> с передачей списка товаров</item>
        ///   <item>Если пользователь сохранил сборку (DialogResult = true):
        ///       <list type="bullet">
        ///         <item><description>Показывает сообщение с информацией о сборке
        ///             (название, себестоимость, цена для клиента, количество компонентов)</description></item>
        ///         <item><description>Предлагает открыть «📋 Мои сборки» для добавления на склад</description></item>
        ///       </list>
        ///   </item>
        /// </list>
        /// </para>
        /// <para>
        /// Сама сборка сохраняется в БД внутри <see cref="ConfiguratorWindow"/>,
        /// здесь только отображается результат.
        /// </para>
        /// </remarks>
        private void OpenConfigurator()
        {
            var dlg = new ConfiguratorWindow(Products);
            if (dlg.ShowDialog() == true)
            {
                MessageBox.Show($"Сборка \"{dlg.Result.Name}\" сохранена!\n" +
                               $"Себестоимость: {dlg.Result.TotalPrice:F2} ₽\n" +
                               $"Цена для клиента: {dlg.Result.ClientPrice:F2} ₽\n" +
                               $"Комплектующих: {dlg.Result.Components.Count}\n\n" +
                               $"Чтобы добавить на склад — откройте \"📋 Мои сборки\"",
                               "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Открывает окно просмотра сохранённых сборок ПК.
        /// </summary>
        /// <remarks>
        /// Передаёт себя (ViewModel) как DataContext окну <see cref="BuildViewerWindow"/>,
        /// чтобы окно имело доступ ко всем данным и командам.
        /// </remarks>
        private void ViewSavedBuilds()
        {
            var dlg = new BuildViewerWindow();
            dlg.DataContext = this;
            dlg.ShowDialog();
        }

        /// <summary>
        /// Загружает сохранённую сборку на склад как единый товар.
        /// </summary>
        /// <param name="buildName">
        /// Название сборки для загрузки. Если пустое или null — метод завершается без действий.
        /// </param>
        /// <remarks>
        /// <para>
        /// Алгоритм:
        /// <list type="number">
        ///   <item>Загружает сборки из JSON-файла через <see cref="DataService"/>
        ///       (сборки хранятся в JSON, а не в PostgreSQL)</item>
        ///   <item>Ищет сборку по названию</item>
        ///   <item>Если не найдена — показывает предупреждение</item>
        ///   <item>Создаёт новый товар:
        ///       <list type="bullet">
        ///         <item><description>Id — из счётчика <see cref="_nextProductId"/></description></item>
        ///         <item><description>Название — имя сборки</description></item>
        ///         <item><description>Категория — «Сборки ПК»</description></item>
        ///         <item><description>Цена — себестоимость сборки (TotalPrice)</description></item>
        ///         <item><description>MinStock = 0, CurrentStock = 1</description></item>
        ///       </list>
        ///   </item>
        ///   <item>Добавляет товар в коллекцию <see cref="Products"/></item>
        ///   <item>Вызывает <see cref="RefreshAll"/> для сохранения в БД</item>
        ///   <item>Показывает сообщение об успехе</item>
        /// </list>
        /// </para>
        /// </remarks>
        private void LoadBuild(string buildName)
        {
            if (string.IsNullOrEmpty(buildName)) return;

            var dataService = new DataService();
            var builds = dataService.LoadBuilds();
            var build = builds.FirstOrDefault(b => b.Name == buildName);

            if (build == null)
            {
                MessageBox.Show("Сборка не найдена");
                return;
            }

            var buildProduct = new Product
            {
                Id = _nextProductId++,
                Name = build.Name,
                Category = "Сборки ПК",
                Price = build.TotalPrice,
                MinStock = 0,
                CurrentStock = 1
            };

            Products.Add(buildProduct);
            RefreshAll();

            MessageBox.Show(
                $"Сборка \"{build.Name}\" добавлена на склад!\n" +
                $"Стоимость: {build.TotalPrice:F2} ₽\n" +
                $"Компонентов: {build.Components.Count}",
                "Готово",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        // ==========================================
        // INotifyPropertyChanged
        // ==========================================

        /// <summary>
        /// Событие изменения свойства. Используется WPF Data Binding для обновления интерфейса.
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
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        /// <summary>
        /// Событие, уведомляющее подписчиков о необходимости установить фокус на поле поиска.
        /// Используется для команды Ctrl+F из MainWindow.
        /// </summary>
        /// <remarks>
        /// MainWindow подписывается на это событие и при его возникновении
        /// устанавливает фокус на TextBox поиска.
        /// </remarks>
        public event Action OnFocusSearch;
    }
}