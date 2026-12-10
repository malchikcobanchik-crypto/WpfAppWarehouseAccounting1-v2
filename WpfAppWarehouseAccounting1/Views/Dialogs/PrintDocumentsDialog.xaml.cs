using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfAppWarehouseAccounting1.Views.Dialogs
{
    public partial class PrintDocumentsDialog : Window
    {
        public string InvoiceNumber => txtInvoiceNumber.Text;

        public PrintDocumentsDialog()
        {
            InitializeComponent();
            txtInvoiceNumber.Text = $"ПК-{DateTime.Now:yyyyMMdd}";
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvoiceNumber.Text))
            {
                MessageBox.Show("Введите номер накладной");
                return;
            }
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}