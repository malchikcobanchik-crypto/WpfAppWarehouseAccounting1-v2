using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Views.Dialogs
{
    public partial class AddBuildToWarehouseDialog : Window
    {
        private readonly PcBuild _build;
        private readonly ObservableCollection<Product> _products;
        private ObservableCollection<ComponentInfo> _componentInfos;
        private decimal _quantity = 1;

        public decimal Quantity => _quantity;

        public AddBuildToWarehouseDialog(PcBuild build, ObservableCollection<Product> products)
        {
            InitializeComponent();
            _build = build;
            _products = products;

            txtBuildName.Text = build.Name;
            txtBuildPrice.Text = $"Цена для клиента: {build.ClientPrice:F2} ₽";

            _componentInfos = new ObservableCollection<ComponentInfo>();

            foreach (var kvp in build.Components)
            {
                var product = products.FirstOrDefault(p => p.Id == kvp.Value.ProductId);
                _componentInfos.Add(new ComponentInfo
                {
                    Name = kvp.Value.Name,
                    ProductId = kvp.Value.ProductId,
                    InStock = product?.CurrentStock ?? 0
                });
            }

            dgComponents.ItemsSource = _componentInfos;
            UpdateComponentInfo(); 
        }

        private void UpdateComponentInfo()
        {
            if (_componentInfos == null)
                return;

            bool canAdd = true;

            foreach (var info in _componentInfos)
            {
                info.Required = _quantity;
                info.Remaining = info.InStock - _quantity;

                if (info.Remaining < 0)
                {
                    info.CanAdd = false;
                    canAdd = false;
                }
                else
                {
                    info.CanAdd = true;
                }
            }

            btnAdd.IsEnabled = canAdd && _quantity > 0;
            dgComponents.Items.Refresh();
        }

        private void Increase_Click(object sender, RoutedEventArgs e)
        {
            _quantity++;
            txtQuantity.Text = _quantity.ToString();
            UpdateComponentInfo();
        }

        private void Decrease_Click(object sender, RoutedEventArgs e)
        {
            if (_quantity > 1)
            {
                _quantity--;
                txtQuantity.Text = _quantity.ToString();
                UpdateComponentInfo(); 
            }
        }

        private void Quantity_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int qty) && qty > 0)
            {
                _quantity = qty;
                UpdateComponentInfo();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }
            foreach (var info in _componentInfos)
            {
                if (info.Remaining < 0)
                {
                    MessageBox.Show($"Не хватает \"{info.Name}\" на складе!\n" +
                                   $"Нужно: {qty}, есть: {info.InStock}");
                    return;
                }
            }

            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }

    public class ComponentInfo
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal InStock { get; set; }
        public decimal Required { get; set; }
        public decimal Remaining { get; set; }
        public bool CanAdd { get; set; } = true;
    }
}