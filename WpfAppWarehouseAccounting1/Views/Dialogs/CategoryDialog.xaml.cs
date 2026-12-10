using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Views.Dialogs
{
    public partial class CategoryDialog : Window
    {
        private ObservableCollection<Category> _categories;
        private int _nextId = 1;

        public CategoryDialog(ObservableCollection<Category> categories)
        {
            InitializeComponent();
            _categories = categories;
            lstCategories.ItemsSource = _categories;

            if (_categories.Count > 0)
                _nextId = _categories.Max(c => c.Id) + 1;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new CategoryEditDialog("");
            if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.CategoryName))
            {
                _categories.Add(new Category { Id = _nextId++, Name = dlg.CategoryName });
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (lstCategories.SelectedItem is Category selected)
            {
                var dlg = new CategoryEditDialog(selected.Name);
                if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.CategoryName))
                {
                    selected.Name = dlg.CategoryName;
                }
            }
            else
            {
                MessageBox.Show("Выберите категорию");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lstCategories.SelectedItem is Category selected)
            {
                if (MessageBox.Show($"Удалить категорию \"{selected.Name}\"?", "Подтверждение",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _categories.Remove(selected);
                }
            }
            else
            {
                MessageBox.Show("Выберите категорию");
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class CategoryEditDialog : Window
    {
        public string CategoryName { get; private set; }
        private TextBox _txtCategory;

        public CategoryEditDialog(string categoryName)
        {
            InitializeComponent(categoryName);
        }

        private void InitializeComponent(string categoryName)
        {
            Title = string.IsNullOrEmpty(categoryName) ? "Добавить категорию" : "Изменить категорию";
            Width = 300;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;

            var grid = new Grid { Margin = new Thickness(15) };
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            _txtCategory = new TextBox
            {
                Text = categoryName,
                Height = 25,
                Margin = new Thickness(0, 0, 0, 10)
            };
            Grid.SetRow(_txtCategory, 0);

            var stack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            var btnOk = new Button
            {
                Content = "OK",
                Width = 80,
                Height = 25,
                Margin = new Thickness(0, 0, 10, 0)
            };
            btnOk.Click += (s, e) =>
            {
                CategoryName = _txtCategory.Text;
                DialogResult = true;
            };

            var btnCancel = new Button
            {
                Content = "Отмена",
                Width = 80,
                Height = 25
            };
            btnCancel.Click += (s, e) => DialogResult = false;

            stack.Children.Add(btnOk);
            stack.Children.Add(btnCancel);
            Grid.SetRow(stack, 1);

            grid.Children.Add(_txtCategory);
            grid.Children.Add(stack);

            Content = grid;
        }
    }
}