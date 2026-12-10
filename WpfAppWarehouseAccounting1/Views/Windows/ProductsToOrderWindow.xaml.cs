using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Views.Windows
{
    public partial class ProductsToOrderWindow : Window
    {
        public ProductsToOrderWindow(ObservableCollection<Product> productsToOrder)
        {
            InitializeComponent();

            icProducts.ItemsSource = productsToOrder;
            txtCount.Text = productsToOrder.Count.ToString();
            if (productsToOrder.Count == 0)
            {
                icProducts.Visibility = Visibility.Collapsed;


                var noItemsText = new TextBlock
                {
                    Text = "✅ Все товары в норме! Заказывать ничего не нужно.",
                    FontSize = 18,
                    Foreground = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(46, 125, 50)),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(40),
                    TextAlignment = TextAlignment.Center
                };

                var grid = icProducts.Parent as Grid;
                if (grid != null)
                {
                    grid.Children.Add(noItemsText);
                    Grid.SetRow(noItemsText, 0);
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}