using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using WpfAppWarehouseAccounting1.Models;
using WpfAppWarehouseAccounting1.Views.Dialogs;

namespace WpfAppWarehouseAccounting1.Views.Windows
{
    public partial class BuildDetailsWindow : Window
    {
        private readonly PcBuild _build;  
        public BuildDetailsWindow(PcBuild build)
        {
            InitializeComponent();

            txtBuildName.Text = build.Name;
            _build = build;

            decimal markupCoefficient = build.TotalPrice > 0
                ? build.ClientPrice / build.TotalPrice
                : 1;

            var components = new ObservableCollection<ComponentRow>();
            foreach (var kvp in build.Components)
            {
                components.Add(new ComponentRow
                {
                    SlotName = kvp.Key,
                    ComponentName = kvp.Value.Name,
                    Price = kvp.Value.Price * markupCoefficient
                });
            }
            dgComponents.ItemsSource = components;

            txtClientPrice.Text = $"{build.ClientPrice:F2} ₽";

            if (build.ClientPrice > 0)
            {
                decimal profit = build.ClientPrice - build.TotalPrice;
                decimal profitPercent = build.TotalPrice > 0 ? (profit / build.TotalPrice * 100) : 0;

                txtProfit.Text = $"{profit:F2} ₽ ({profitPercent:F1}%)";
            }
            else
            {
                txtProfit.Text = "0.00 ₽ (0%)";
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void PrintDocuments_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new PrintDocumentsDialog();
            if (dlg.ShowDialog() == true)
            {
                var generator = new Services.DocumentGenerator();
                generator.GenerateDocuments(
                    _build,
                    dlg.InvoiceNumber
                );
            }
        }
    }

    public class ComponentRow
    {
        public string SlotName { get; set; }
        public string ComponentName { get; set; }
        public decimal Price { get; set; }
    }
}