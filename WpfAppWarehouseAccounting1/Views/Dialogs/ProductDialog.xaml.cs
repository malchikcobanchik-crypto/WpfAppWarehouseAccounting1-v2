using System.Collections.ObjectModel;
using System.Windows;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Views.Dialogs
{
    public partial class ProductDialog : Window
    {
        public Product Result { get; private set; }

        public ProductDialog(Product product, ObservableCollection<Category> categories)
        {
            InitializeComponent();
            Result = product;
            cmbCategory.ItemsSource = categories;

            txtName.Text = product.Name;
            txtPrice.Text = product.Price.ToString();
            txtMinStock.Text = product.MinStock.ToString();

            if (!string.IsNullOrEmpty(product.Category))
            {
                foreach (var cat in categories)
                {
                    if (cat.Name == product.Category)
                    {
                        cmbCategory.SelectedItem = cat;
                        break;
                    }
                }
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out var price) || price < 0)
            {
                MessageBox.Show("Некорректная цена");
                return;
            }
            if (!decimal.TryParse(txtMinStock.Text, out var minStock) || minStock < 0)
            {
                MessageBox.Show("Некорректный мин. остаток");
                return;
            }

            Result.Name = txtName.Text.Trim();
            Result.Category = (cmbCategory.SelectedItem as Category)?.Name ?? "Без категории";
            Result.Price = price;
            Result.MinStock = minStock;

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}