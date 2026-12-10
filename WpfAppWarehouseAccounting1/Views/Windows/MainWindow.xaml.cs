using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfAppWarehouseAccounting1.Models;
using WpfAppWarehouseAccounting1.ViewModels;
using WpfAppWarehouseAccounting1.Views.Dialogs;
using WpfAppWarehouseAccounting1.Views.Windows;

namespace WpfAppWarehouseAccounting1.Views.Windows
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var viewModel = new ViewModels.WarehouseViewModel();
            DataContext = viewModel;
            viewModel.OnFocusSearch += () =>
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
            };
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            viewModel?.AddProductCommand.Execute(null);
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            viewModel?.EditProductCommand.Execute(null);
        }

        private void IncomingOperation_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            if (viewModel?.SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар для операции прихода");
                return;
            }

            var dlg = new OperationDialog(viewModel.SelectedProduct, OperationType.Incoming);
            if (dlg.ShowDialog() == true)
            {
                var op = dlg.Result;
                op.Id = viewModel.GetNextOperationId();
                op.ProductId = viewModel.SelectedProduct.Id;
                op.ProductName = viewModel.SelectedProduct.Name;
                viewModel.Operations.Add(op);
                viewModel.RefreshAll();
            }
        }

        private void OutgoingOperation_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            if (viewModel?.SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар для операции расхода");
                return;
            }

            var dlg = new OperationDialog(viewModel.SelectedProduct, OperationType.Outgoing);
            if (dlg.ShowDialog() == true)
            {
                var op = dlg.Result;
                op.Id = viewModel.GetNextOperationId();
                op.ProductId = viewModel.SelectedProduct.Id;
                op.ProductName = viewModel.SelectedProduct.Name;
                viewModel.Operations.Add(op);
                viewModel.RefreshAll();
            }
        }

        private void UndoOperation_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            viewModel?.UndoOperationCommand.Execute(null);
        }

        private void OpenBuilds_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            viewModel?.ViewBuildsCommand.Execute(null);
        }

        private void OpenCategories_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            viewModel?.ManageCategoriesCommand.Execute(null);
        }

        private void OpenConfigurator_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            viewModel?.ConfiguratorCommand.Execute(null);
        }
        private void ProductsToOrder_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            if (viewModel != null)
            {
                var dlg = new ProductsToOrderWindow(viewModel.ProductsToOrder);
                dlg.ShowDialog();
            }
        }
        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as WarehouseViewModel;
            viewModel?.DeleteProductCommand.Execute(null);
        }

        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var txtSearchHint = FindName("txtSearchHint") as TextBlock;
            if (txtSearchHint != null)
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearchHint.Visibility = System.Windows.Visibility.Visible;
                }
                else
                {
                    txtSearchHint.Visibility = System.Windows.Visibility.Collapsed;
                }
            }
        }
        private void Backup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dataService = new Services.DataService();
                string backupPath = dataService.CreateBackup();

                MessageBox.Show(
                    $"Резервная копия создана!\n\n{backupPath}",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFolderDialog
            {
                Title = "Выберите папку с резервной копией"
            };

            if (dlg.ShowDialog() == true)
            {
                var result = MessageBox.Show(
                    "Текущие данные будут заменены данными из резервной копии.\n\nПродолжить?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var dataService = new Services.DataService();
                        dataService.RestoreFromBackup(dlg.FolderName);

                        var viewModel = DataContext as ViewModels.WarehouseViewModel;
                        viewModel?.RefreshAll();

                        MessageBox.Show("Данные восстановлены!", "Готово",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void MigrateData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var sqlService = new Services.SqlDataService();
                var existingProducts = sqlService.LoadProducts();
                var existingOps = sqlService.LoadOperations();

                if (existingProducts.Count > 0 || existingOps.Count > 0)
                {
                    var warningResult = MessageBox.Show(
                        $"⚠️ В базе данных УЖЕ есть данные!\n\n" +
                        $"Товаров в БД: {existingProducts.Count}\n" +
                        $"Операций в БД: {existingOps.Count}\n\n" +
                        "Перенос ЗАМЕНИТ все данные в БД на данные из JSON.\n" +
                        "Старые данные в БД будут УДАЛЕНЫ!\n\n" +
                        "Продолжить?",
                        "ВНИМАНИЕ: Данные будут заменены!",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (warningResult != MessageBoxResult.Yes)
                        return;
                }
                else
                {
                    var result = MessageBox.Show(
                        "Перенести данные из JSON файлов в PostgreSQL?\n\n" +
                        "База данных сейчас пуста.",
                        "Подтверждение переноса",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result != MessageBoxResult.Yes)
                        return;
                }
                var jsonService = new Services.DataService();

                int catCount = 0, prodCount = 0, opCount = 0, buildCount = 0;

                try
                {
                    var categories = jsonService.LoadCategories();
                    if (categories.Count > 0)
                    {
                        sqlService.SaveCategories(categories);
                        catCount = categories.Count;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка переноса категорий: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                try
                {
                    var products = jsonService.LoadProducts();
                    if (products.Count > 0)
                    {
                        sqlService.SaveProducts(products);
                        prodCount = products.Count;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка переноса товаров: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                try
                {
                    var operations = jsonService.LoadOperations();
                    if (operations.Count > 0)
                    {
                        sqlService.SaveOperations(operations);
                        opCount = operations.Count;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка переноса операций: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }


                try
                {
                    var builds = jsonService.LoadBuilds();
                    if (builds.Count > 0)
                    {
                        sqlService.SaveBuilds(builds);
                        buildCount = builds.Count;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка переноса сборок: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                try
                {
                    var ids = jsonService.LoadIds();
                    sqlService.SaveIds(ids.NextProductId, ids.NextOperationId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка переноса настроек ID: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBox.Show(
                    $"✅ Данные успешно перенесены в PostgreSQL!\n\n" +
                    $"📁 Категории: {catCount} шт.\n" +
                    $"📦 Товары: {prodCount} шт.\n" +
                    $"📋 Операции: {opCount} шт.\n" +
                    $"🖥️ Сборки: {buildCount} шт.\n\n" +
                    "Кнопка оставлена для возможного повторного использования.",
                    "Перенос завершён",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Критическая ошибка переноса:\n\n{ex.Message}\n\n{ex.StackTrace}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {

            if (Keyboard.FocusedElement is TextBox || Keyboard.FocusedElement is ComboBox)
            {
                if (!Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
                    return;
            }

            // Ctrl+N — Добавить товар
            if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
            {
                AddProduct_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+E — Редактировать
            else if (e.Key == Key.E && Keyboard.Modifiers == ModifierKeys.Control)
            {
                EditProduct_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+D — Удалить
            else if (e.Key == Key.D && Keyboard.Modifiers == ModifierKeys.Control)
            {
                DeleteProduct_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+I — Приход
            else if (e.Key == Key.I && Keyboard.Modifiers == ModifierKeys.Control)
            {
                IncomingOperation_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+O — Расход
            else if (e.Key == Key.O && Keyboard.Modifiers == ModifierKeys.Control)
            {
                OutgoingOperation_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+Z — Отменить операцию
            else if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control)
            {
                UndoOperation_Click(sender, e);
                e.Handled = true;
            }
            // F5 — Обновить
            else if (e.Key == Key.F5)
            {
                RefreshData_Click(sender, e); 
                e.Handled = true;
            }
            // Ctrl+F — Фокус на поиск
            else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
                e.Handled = true;
            }
            // Escape — Сбросить поиск
            else if (e.Key == Key.Escape)
            {
                txtSearch.Text = "";
                e.Handled = true;
            }
        }
        private void RefreshData_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as ViewModels.WarehouseViewModel;
            viewModel?.RefreshData();

            MessageBox.Show("Данные обновлены!", "Обновление",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}