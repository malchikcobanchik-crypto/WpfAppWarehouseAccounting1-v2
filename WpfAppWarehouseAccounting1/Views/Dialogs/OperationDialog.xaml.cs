using System;
using System.Windows;
using WpfAppWarehouseAccounting1.Models;  

namespace WpfAppWarehouseAccounting1.Views.Dialogs
{
    public partial class OperationDialog : Window
    {
        public Operation Result { get; private set; }

        public OperationDialog(Product product, OperationType type)
        {
            InitializeComponent();
            Result = new Operation { Type = type, Date = DateTime.Now };

            txtTitle.Text = type == OperationType.Incoming ? "Приход товара" : "Расход товара";
            txtProduct.Text = product.Name;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(txtQuantity.Text, out var qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }

            Result.Quantity = (int)qty;
            Result.Date = DateTime.Now;
            Result.Comment = txtComment.Text.Trim();

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}