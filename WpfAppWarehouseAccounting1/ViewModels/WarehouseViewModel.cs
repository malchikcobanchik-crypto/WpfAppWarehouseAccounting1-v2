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
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        private readonly SqlDataService _dataService = new SqlDataService();

        private ObservableCollection<Product> _products = new();
        private ObservableCollection<Operation> _operations = new();
        private ObservableCollection<Category> _categories = new();
        private ObservableCollection<Category> _categoryFilterItems = new();
        private ObservableCollection<Product> _filteredProducts = new();
        private ObservableCollection<Product> _productsToOrder = new();
        private ObservableCollection<PcBuild> _savedBuilds = new();

        private string _searchText = "";
        private Category _selectedCategoryFilter;
        private string _minPriceFilter = "";
        private string _maxPriceFilter = "";
        private bool _showLowStockOnly;
        private Product _selectedProduct;


        private int _nextProductId = 1;
        private int _nextOperationId = 1;
        public int NextProductId => _nextProductId;
        public int NextOperationId => _nextOperationId;

        public WarehouseViewModel()
        {
            LoadData();
            UpdateCategoryFilter();
            RefreshAll();
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set { _products = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Operation> Operations
        {
            get => _operations;
            set { _operations = value; OnPropertyChanged(); }
        }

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


        public ObservableCollection<Category> CategoryFilterItems
        {
            get => _categoryFilterItems;
            set { _categoryFilterItems = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Product> FilteredProducts
        {
            get => _filteredProducts;
            set { _filteredProducts = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Product> ProductsToOrder
        {
            get => _productsToOrder;
            set { _productsToOrder = value; OnPropertyChanged(); }
        }

        public ObservableCollection<PcBuild> SavedBuilds
        {
            get => _savedBuilds;
            set { _savedBuilds = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); UpdateFilteredProducts(); }
        }

        public string MinPriceFilter
        {
            get => _minPriceFilter;
            set { _minPriceFilter = value; OnPropertyChanged(); UpdateFilteredProducts(); }
        }

        public string MaxPriceFilter
        {
            get => _maxPriceFilter;
            set { _maxPriceFilter = value; OnPropertyChanged(); UpdateFilteredProducts(); }
        }

        public bool ShowLowStockOnly
        {
            get => _showLowStockOnly;
            set { _showLowStockOnly = value; OnPropertyChanged(); UpdateFilteredProducts(); }
        }

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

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

        public ICommand AddProductCommand => new RelayCommand(_ => AddProduct());
        public ICommand EditProductCommand => new RelayCommand(_ => EditProduct());
        public ICommand DeleteProductCommand => new RelayCommand(_ => DeleteProduct());
        public ICommand AddOperationCommand => new RelayCommand(p => AddOperation(p?.ToString()));
        public ICommand UndoOperationCommand => new RelayCommand(_ => UndoLastOperation());
        public ICommand ManageCategoriesCommand => new RelayCommand(_ => ManageCategories());
        public ICommand ClearFiltersCommand => new RelayCommand(_ => ClearFilters());

        public ICommand ConfiguratorCommand => new RelayCommand(_ => OpenConfigurator());
        public ICommand ViewBuildsCommand => new RelayCommand(_ => ViewSavedBuilds());
        public ICommand LoadBuildCommand => new RelayCommand(p => LoadBuild(p?.ToString()));

        public ICommand IncomingCommand { get; }
        public ICommand OutgoingCommand { get; }
        public ICommand UndoCommand { get; }
        public ICommand FocusSearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ClearSearchCommand { get; }

        public int GetNextProductId()
        {
            return _nextProductId++;
        }

        public int GetNextOperationId()
        {
            return _nextOperationId++;
        }

        public void SaveIds()
        {
            _dataService.SaveIds(_nextProductId, _nextOperationId);
        }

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

        private void ManageCategories()
        {
            var dlg = new CategoryDialog(Categories);
            dlg.ShowDialog();
            OnPropertyChanged(nameof(Categories));
            UpdateCategoryFilter();
            UpdateFilteredProducts();
            SaveData();
        }

        public void RefreshAll()
        {
            RecalculateStock();
            UpdateFilteredProducts();
            SaveData();
        }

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

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        private decimal _totalWarehouseValue;

        public decimal TotalWarehouseValue
        {
            get => _totalWarehouseValue;
            set { _totalWarehouseValue = value; OnPropertyChanged(); }
        }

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

        private void ClearFilters()
        {
            SearchText = string.Empty;
            SelectedCategoryFilter = CategoryFilterItems.FirstOrDefault(); 
            MinPriceFilter = string.Empty;
            MaxPriceFilter = string.Empty;
            ShowLowStockOnly = false;
        }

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

        private void ViewSavedBuilds()
        {
            var dlg = new BuildViewerWindow();
            dlg.DataContext = this;
            dlg.ShowDialog();
        }
        public void RefreshData()
        {
            LoadData();
            UpdateFilteredProducts();
        }

        public event Action OnFocusSearch;
    }
}