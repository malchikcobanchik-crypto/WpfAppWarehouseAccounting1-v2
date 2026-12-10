using System.Collections.ObjectModel;
using System.Windows;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Views.Dialogs
{
    public partial class SelectComponentDialog : Window
    {
        public Product SelectedProduct { get; private set; }
        public SelectComponentDialog(IEnumerable<Product> products, string slotName)
        {
            InitializeComponent();
            txtCategory.Text = $"Выберите: {slotName}";
            dgProducts.ItemsSource = products;  
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product product)
            {
                SelectedProduct = product;
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Выберите товар из списка");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}