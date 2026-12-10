using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfAppWarehouseAccounting1.Models;
using WpfAppWarehouseAccounting1.Services;

namespace WpfAppWarehouseAccounting1.Views.Windows
{
    public partial class ConfiguratorWindow : Window
    {
        private readonly ObservableCollection<Product> _products;
        private readonly ObservableCollection<SlotItem> _slots;
        private bool _isUpdating = false; 

        private static readonly Dictionary<string, string[]> SlotToCategories = new Dictionary<string, string[]>
        {
            { "Процессор", new[] { "Processors", "Процессоры", "процессор" } },
            { "Материнская плата", new[] { "Motherboards", "Motherboard", "Материнские платы", "материнская плата" } },
            { "Видеокарта", new[] { "Video Graphics Cards", "Video Card", "Graphics Cards", "Видеокарты", "видеокарта" } },
            { "Оперативная память", new[] { "RAM", "Memory", "Оперативная память", "ram" } },
            { "Накопитель (SSD/HDD)", new[] { "Solid State Drivers", "SSD", "HDD", "Storage", "накопитель", "ssd", "hdd" } },
            { "Блок питания", new[] { "Power-Supply", "Power Supply", "PSU", "Блоки питания", "блок питания", "power" } },
            { "Корпус", new[] { "Cases", "Case", "Корпуса", "корпус", "case" } },
            { "Охлаждение", new[] { "Processor coolers", "Cooling", "Coolers", "Охлаждение", "кулеры", "охлаждение" } },
            { "Моддинг Кабели", new[] { "Modding Cables", "Cables", "Кабели", "modding cables", "кабели" } }
        };

        public PcBuild Result { get; private set; }

        private static readonly string[] DefaultSlots = new[]
        {
            "Процессор",
            "Материнская плата",
            "Видеокарта",
            "Оперативная память",
            "Накопитель (SSD/HDD)",
            "Блок питания",
            "Корпус",
            "Охлаждение",
            "Моддинг Кабели"
        };

        public ConfiguratorWindow(ObservableCollection<Product> products)
        {
            InitializeComponent();
            _products = products;

            _slots = new ObservableCollection<SlotItem>();
            foreach (var slot in DefaultSlots)
            {
                _slots.Add(new SlotItem { SlotName = slot });
            }
            dgComponents.ItemsSource = _slots;

            txtProfitPercent.Text = "20";

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = _slots.Where(s => s.SelectedProduct != null)
                                  .Sum(s => s.Price);

            txtCostPrice.Text = $"{total:F2} ₽";

            RecalculateFromPercent();
        }

        private void RecalculateFromPercent()
        {
            if (_isUpdating) return;
            _isUpdating = true;

            try
            {
                decimal costPrice = _slots.Where(s => s.SelectedProduct != null).Sum(s => s.Price);

                if (decimal.TryParse(txtProfitPercent.Text, out decimal percent) && percent >= 0)
                {
                    decimal clientPrice = costPrice * (1 + percent / 100);
                    txtClientPrice.Text = $"{clientPrice:F2}";
                }

                UpdateProfit();
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void RecalculateFromPrice()
        {
            if (_isUpdating) return;
            _isUpdating = true;

            try
            {
                decimal costPrice = _slots.Where(s => s.SelectedProduct != null).Sum(s => s.Price);

                if (decimal.TryParse(txtClientPrice.Text, out decimal clientPrice) && costPrice > 0)
                {
                    decimal percent = ((clientPrice / costPrice) - 1) * 100;
                    txtProfitPercent.Text = $"{percent:F1}";
                }
                else if (costPrice == 0)
                {
                    txtProfitPercent.Text = "0";
                }

                UpdateProfit();
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void UpdateProfit()
        {
            decimal costPrice = _slots.Where(s => s.SelectedProduct != null).Sum(s => s.Price);

            if (decimal.TryParse(txtClientPrice.Text, out decimal clientPrice))
            {
                decimal profit = clientPrice - costPrice;
                decimal profitPercent = costPrice > 0 ? (profit / costPrice * 100) : 0;

                txtProfit.Text = $"Наценка: {profit:F2} ₽ ({profitPercent:F1}%)";

                txtProfit.Foreground = profit >= 0
                    ? new SolidColorBrush(Color.FromRgb(46, 125, 50))
                    : new SolidColorBrush(Color.FromRgb(198, 40, 40));
            }
            else
            {
                txtProfit.Text = $"Наценка: 0.00 ₽ (0%)";
                txtProfit.Foreground = new SolidColorBrush(Color.FromRgb(46, 125, 50));
            }
        }

        private void ProfitPercent_TextChanged(object sender, TextChangedEventArgs e)
        {
            RecalculateFromPercent();
        }

        private void ClientPrice_TextChanged(object sender, TextChangedEventArgs e)
        {
            RecalculateFromPrice();
        }

        private void SelectComponent_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is SlotItem slot)
            {
                string[] categories = null;
                SlotToCategories.TryGetValue(slot.SlotName, out categories);

                var available = _products
                    .Where(p => p.CurrentStock > 0)
                    .Where(p =>
                    {
                        if (categories == null) return true;
                        var productCategory = p.Category?.ToLower() ?? "";
                        return categories.Any(cat => productCategory.Contains(cat.ToLower()));
                    })
                    .ToList();

                var dlg = new Views.Dialogs.SelectComponentDialog(available, slot.SlotName);
                if (dlg.ShowDialog() == true && dlg.SelectedProduct != null)
                {
                    slot.SelectedProduct = dlg.SelectedProduct;
                    slot.SelectedName = dlg.SelectedProduct.Name;
                    slot.Price = dlg.SelectedProduct.Price;
                    UpdateTotal();
                }
            }
        }

        private void SaveBuild_Click(object sender, RoutedEventArgs e)
        {
            Result = new PcBuild
            {
                Id = 0,
                Name = txtBuildName.Text.Trim(),
                CreatedDate = DateTime.Now,
                Components = _slots
                    .Where(s => s.SelectedProduct != null)
                    .ToDictionary(
                        s => s.SlotName,
                        s => new BuildComponent
                        {
                            ProductId = s.SelectedProduct.Id,
                            Name = s.SelectedProduct.Name,
                            Price = s.SelectedProduct.Price
                        }
                    ),
                TotalPrice = _slots.Where(s => s.SelectedProduct != null).Sum(s => s.Price),
                ClientPrice = decimal.TryParse(txtClientPrice.Text, out var price) ? price : 0
            };

            if (Result.Components.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одно комплектующее");
                return;
            }

            var dataService = new DataService();
            dataService.SaveBuild(Result);

            MessageBox.Show($"Сборка \"{Result.Name}\" сохранена!\n" +
                           $"Себестоимость: {Result.TotalPrice:F2} ₽\n" +
                           $"Цена для клиента: {Result.ClientPrice:F2} ₽",
                           "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }

    public class SlotItem : System.ComponentModel.INotifyPropertyChanged
    {
        private string _slotName;
        private string _selectedName = "—";
        private Product _selectedProduct;
        private decimal _price;

        public string SlotName
        {
            get => _slotName;
            set { _slotName = value; OnPropertyChanged(); }
        }

        public string SelectedName
        {
            get => _selectedName;
            set { _selectedName = value; OnPropertyChanged(); }
        }

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(prop));
    }
}