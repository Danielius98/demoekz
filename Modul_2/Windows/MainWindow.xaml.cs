using Modul_2.Models;
using Modul_2.ViewControllers;
using Modul_2.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Modul_2
{
    public partial class MainWindow : Window
    {
        private User? CurrentUser { get; set; }
        private List<Product> AllProducts { get; set; }

        public MainWindow(User? user = null)
        {
            InitializeComponent();
            CurrentUser = user;
            AllProducts = new List<Product>(AppContext.Products);
            
            if (user != null)
            {
                RunUserName.Text = user.Name;

                switch(user.Role.Name)
                {
                    case "Пользователь":
                        {
                            //todo
                            break;
                        }
                    case "Менеджер":
                        {
                            PanelFind.Visibility = Visibility.Visible;
                            ButtonOrder.Visibility = Visibility.Visible;
                            InitializeSearchAndFilter();
                            break;
                        }
                    case "Админ":
                        {
                            PanelFind.Visibility = Visibility.Visible;
                            ButtonOrder.Visibility = Visibility.Visible;
                            PanelCRUD.Visibility = Visibility.Visible;
                            BoxProducts.MouseDoubleClick += MouseDoubleClickEditProduct;
                            InitializeSearchAndFilter();
                            break;
                        }
                }
            }
            else
            {
                RunUserName.Text = "гость";
            }

            RefreshProducts();
        }

        private void InitializeSearchAndFilter()
        {
            // Инициализация поиска
            BoxFind.TextChanged += BoxFind_TextChanged;
            
            // Инициализация сортировки
            RadioUpp.Checked += RadioSort_Checked;
            RadioDown.Checked += RadioSort_Checked;
            
            // Инициализация фильтра по поставщикам
            ComboSuppliers.SelectionChanged += ComboSuppliers_SelectionChanged;
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            ComboSuppliers.Items.Clear();
            ComboSuppliers.Items.Add(new ComboBoxItem { Content = "Все поставщики" });
            
            var suppliers = AppContext.DbContext.Products
                .Where(p => !string.IsNullOrWhiteSpace(p.Supplier))
                .Select(p => p.Supplier)
                .Distinct()
                .OrderBy(s => s)
                .ToList();
            
            foreach (var supplier in suppliers)
            {
                ComboSuppliers.Items.Add(new ComboBoxItem { Content = supplier });
            }
            
            ComboSuppliers.SelectedIndex = 0;
        }

        public void RefreshProducts()
        {
            AllProducts = new List<Product>(AppContext.Products);
            ApplyFiltersAndSort();
        }

        private void ApplyFiltersAndSort()
        {
            var filteredProducts = AllProducts.AsEnumerable();

            // Поиск
            if (!string.IsNullOrWhiteSpace(BoxFind.Text))
            {
                var searchTerm = BoxFind.Text.ToLower();
                filteredProducts = filteredProducts.Where(p =>
                    (!string.IsNullOrEmpty(p.Name) && p.Name.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Сategory) && p.Сategory.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Description) && p.Description.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Manufacturer) && p.Manufacturer.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Supplier) && p.Supplier.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.SKU) && p.SKU.ToLower().Contains(searchTerm)));
            }

            // Фильтр по поставщику
            if (ComboSuppliers.SelectedItem is ComboBoxItem selectedSupplier && 
                selectedSupplier.Content.ToString() != "Все поставщики")
            {
                filteredProducts = filteredProducts.Where(p => 
                    p.Supplier == selectedSupplier.Content.ToString());
            }

            // Сортировка
            if (RadioUpp.IsChecked == true)
            {
                filteredProducts = filteredProducts.OrderBy(p => p.Price);
            }
            else if (RadioDown.IsChecked == true)
            {
                filteredProducts = filteredProducts.OrderByDescending(p => p.Price);
            }
            else
            {
                filteredProducts = filteredProducts.OrderBy(p => p.Id);
            }

            DrawProduct(filteredProducts.ToList());
        }

        public void DrawProduct(List<Product> products)
        {
            BoxProducts.ItemsSource = products.Select(p => new ProductItemController(p));
            
            // Показываем сообщение, если товары не найдены
            if (products.Count == 0)
            {
                var emptyText = new TextBlock
                {
                    Text = "Товары не найдены",
                    FontSize = 18,
                    Foreground = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(128, 128, 128)),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(20)
                };
                // Это будет обработано через ItemsSource, поэтому просто оставляем пустой список
            }
        }

        private void ButtonExit(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", 
                "Подтверждение", 
                MessageBoxButton.YesNo, 
                MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                AuthWindow auth = new AuthWindow();
                auth.Show();
                this.Close();
            }
        }

        private void ButtonRemoveProduct(object sender, RoutedEventArgs e)
        {
            if (BoxProducts.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для удаления.", 
                    "Внимание", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить выбранный товар?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (BoxProducts.SelectedItem is ProductItemController controller)
                {
                    if (controller.DataContext is Product product)
                    {
                        AppContext.DbContext.Products.Remove(product);
                        AppContext.SaveChanges();
                        RefreshProducts();
                        
                        MessageBox.Show("Товар успешно удален.", 
                            "Успех", 
                            MessageBoxButton.OK, 
                            MessageBoxImage.Information);
                    }
                }
            }
        }

        private void ButtonAddProduct(object sender, RoutedEventArgs e)
        {
            ProductEditWindow editWindow = new ProductEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                RefreshProducts();
                LoadSuppliers();
                MessageBox.Show("Товар успешно добавлен.", 
                    "Успех", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Information);
            }
        }

        private void MouseDoubleClickEditProduct(object sender, MouseButtonEventArgs e)
        {
            if (BoxProducts.SelectedItem == null)
                return;

            if (BoxProducts.SelectedItem is ProductItemController controller)
            {
                if (controller.DataContext is Product product)
                {
                    ProductEditWindow editWindow = new ProductEditWindow(product);
                    if (editWindow.ShowDialog() == true)
                    {
                        RefreshProducts();
                        LoadSuppliers();
                        MessageBox.Show("Товар успешно обновлен.", 
                            "Успех", 
                            MessageBoxButton.OK, 
                            MessageBoxImage.Information);
                    }
                }
            }
        }

        private void ButtonListRequest(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция списка заказов будет реализована позже.", 
                "Информация", 
                MessageBoxButton.OK, 
                MessageBoxImage.Information);
        }

        private void BoxFind_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void RadioSort_Checked(object sender, RoutedEventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void ComboSuppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSort();
        }
    }
}