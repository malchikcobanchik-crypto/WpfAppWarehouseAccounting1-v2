using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using WpfAppWarehouseAccounting1.Models;
using WpfAppWarehouseAccounting1.Services;
using WpfAppWarehouseAccounting1.ViewModels;
using WpfAppWarehouseAccounting1.Views.Dialogs;

namespace WpfAppWarehouseAccounting1.Views.Windows
{
    public partial class BuildViewerWindow : Window
    {
        private readonly DataService _dataService;
        private ObservableCollection<PcBuild> _builds;

        public BuildViewerWindow()
        {
            InitializeComponent();
            _dataService = new DataService();
            LoadBuilds();
        }

        private void LoadBuilds()
        {
            _builds = _dataService.LoadBuilds();
            dgBuilds.ItemsSource = _builds;
        }

        private void DgBuilds_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ViewDetails();
        }

        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            ViewDetails();
        }

        private void ViewDetails()
        {
            if (dgBuilds.SelectedItem is PcBuild build)
            {
                var dlg = new BuildDetailsWindow(build);
                dlg.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите сборку из списка");
            }
        }

        private void AddToWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (dgBuilds.SelectedItem is not PcBuild build)
            {
                MessageBox.Show("Выберите сборку из списка");
                return;
            }

            var viewModel = DataContext as WarehouseViewModel;
            if (viewModel == null)
            {
                MessageBox.Show("Ошибка: не удалось получить доступ к складу");
                return;
            }

            var dlg = new AddBuildToWarehouseDialog(build, viewModel.Products);
            if (dlg.ShowDialog() == true)
            {
                decimal qty = dlg.Quantity;
                foreach (var kvp in build.Components)
                {
                    var product = viewModel.Products.FirstOrDefault(p => p.Id == kvp.Value.ProductId);
                    if (product != null)
                    {
                        var operation = new Operation
                        {
                            Id = viewModel.GetNextOperationId(),
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Type = OperationType.Outgoing,
                            Quantity = (int)qty,
                            Date = DateTime.Now,
                            Comment = $"Списано для сборки \"{build.Name}\""
                        };

                        viewModel.Operations.Add(operation);
                    }
                }

                var buildProduct = new Product
                {
                    Id = viewModel.GetNextProductId(),
                    Name = $"{build.Name} (x{qty})",
                    Category = "Сборки ПК",
                    Price = build.TotalPrice,
                    MinStock = 0,
                    CurrentStock = qty
                };

                viewModel.Products.Add(buildProduct);

                var incomingOperation = new Operation
                {
                    Id = viewModel.GetNextOperationId(),
                    ProductId = buildProduct.Id,
                    ProductName = buildProduct.Name,
                    Type = OperationType.Incoming, 
                    Quantity = (int)qty,
                    Date = DateTime.Now,
                    Comment = $"Добавлена сборка \"{build.Name}\""
                };

                viewModel.Operations.Add(incomingOperation);

                viewModel.RefreshAll();

                MessageBox.Show(
                    $"Добавлено на склад:\n" +
                    $"• {build.Name} — {qty} шт.\n" +
                    $"• Себестоимость: {build.TotalPrice:F2} ₽/шт.\n" +
                    $"• Сумма позиции: {build.TotalPrice * qty:F2} ₽\n" +
                    $"• Списано комплектующих: {build.Components.Count} позиций",
                    "Успешно",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void LoadBuild_Click(object sender, RoutedEventArgs e)
        {
            if (dgBuilds.SelectedItem is PcBuild build)
            {
                var viewModel = DataContext as WarehouseViewModel;
                if (viewModel != null)
                {
                    var buildProduct = new Product
                    {
                        Name = build.Name,
                        Category = "Сборки ПК",
                        Price = build.ClientPrice > 0 ? build.ClientPrice : build.TotalPrice,
                        MinStock = 0,
                        CurrentStock = 1
                    };

                    viewModel.Products.Add(buildProduct);
                    viewModel.RefreshAll();

                    MessageBox.Show($"Сборка \"{build.Name}\" добавлена на склад!");
                }
            }
            else
            {
                MessageBox.Show("Выберите сборку из списка");
            }
        }

        private void DeleteBuild_Click(object sender, RoutedEventArgs e)
        {
            if (dgBuilds.SelectedItem is PcBuild build)
            {
                var result = MessageBox.Show(
                    $"Удалить сборку \"{build.Name}\"?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _dataService.DeleteBuild(build.Id);
                    LoadBuilds();
                }
            }
            else
            {
                MessageBox.Show("Выберите сборку для удаления");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}