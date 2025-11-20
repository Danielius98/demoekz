using Modul_2.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace Modul_2.Windows
{
    public partial class ProductEditWindow : Window
    {
        public Product Product { get; private set; }
        private bool IsEditMode { get; set; }

        public ProductEditWindow(Product? product = null)
        {
            InitializeComponent();
            
            if (product != null)
            {
                IsEditMode = true;
                Product = product;
                LoadProductData();
                Title = "Редактирование товара";
            }
            else
            {
                IsEditMode = false;
                Product = new Product();
                Title = "Добавление товара";
            }
        }

        private void LoadProductData()
        {
            TextBoxName.Text = Product.Name;
            TextBoxSKU.Text = Product.SKU;
            TextBoxCategory.Text = Product.Сategory;
            TextBoxDescription.Text = Product.Description;
            TextBoxManufacturer.Text = Product.Manufacturer;
            TextBoxSupplier.Text = Product.Supplier;
            TextBoxPrice.Text = Product.Price.ToString();
            TextBoxCount.Text = Product.Count.ToString();
            TextBoxDiscount.Text = Product.Discount.ToString();
            
            // Установка единицы измерения
            var unitItem = ComboBoxUnit.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == Product.Unit);
            if (unitItem != null)
            {
                ComboBoxUnit.SelectedItem = unitItem;
            }
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (!ValidateInput())
            {
                return;
            }

            // Сохранение данных
            Product.Name = TextBoxName.Text.Trim();
            Product.SKU = TextBoxSKU.Text.Trim();
            Product.Сategory = TextBoxCategory.Text.Trim();
            Product.Description = TextBoxDescription.Text.Trim();
            Product.Manufacturer = TextBoxManufacturer.Text.Trim();
            Product.Supplier = TextBoxSupplier.Text.Trim();
            
            if (double.TryParse(TextBoxPrice.Text, out double price))
            {
                Product.Price = price;
            }
            
            if (int.TryParse(TextBoxCount.Text, out int count))
            {
                Product.Count = count;
            }
            
            if (int.TryParse(TextBoxDiscount.Text, out int discount))
            {
                Product.Discount = Math.Max(0, Math.Min(100, discount)); // Ограничение 0-100%
            }
            
            Product.Unit = (ComboBoxUnit.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "шт";

            // Если это новый товар, добавляем его в список
            if (!IsEditMode)
            {
                Product.Id = AppContext.DbContext.Products.Any() 
                    ? AppContext.DbContext.Products.Max(p => p.Id) + 1 
                    : 1;
                AppContext.DbContext.Products.Add(Product);
            }
            else
            {
                AppContext.DbContext.Products.Update(Product);
            }

            AppContext.SaveChanges();
            DialogResult = true;
            Close();
        }

        private bool ValidateInput()
        {
            TextBlockError.Visibility = Visibility.Collapsed;
            var errors = new System.Collections.Generic.List<string>();

            // Проверка названия
            if (string.IsNullOrWhiteSpace(TextBoxName.Text))
            {
                errors.Add("Название товара обязательно для заполнения.");
            }

            // Проверка цены
            if (!double.TryParse(TextBoxPrice.Text, out double price) || price < 0)
            {
                errors.Add("Цена должна быть положительным числом.");
            }

            // Проверка количества
            if (!int.TryParse(TextBoxCount.Text, out int count) || count < 0)
            {
                errors.Add("Количество должно быть неотрицательным целым числом.");
            }

            // Проверка скидки
            if (!int.TryParse(TextBoxDiscount.Text, out int discount) || discount < 0 || discount > 100)
            {
                errors.Add("Скидка должна быть числом от 0 до 100.");
            }

            // Проверка артикула (если заполнен)
            if (!string.IsNullOrWhiteSpace(TextBoxSKU.Text))
            {
                // Проверка на уникальность артикула
                var existingProduct = AppContext.DbContext.Products.FirstOrDefault(p => 
                    !string.IsNullOrWhiteSpace(p.SKU) &&
                    p.SKU == TextBoxSKU.Text.Trim() && 
                    (IsEditMode ? p.Id != Product.Id : true));
                
                if (existingProduct != null)
                {
                    errors.Add("Товар с таким артикулом уже существует.");
                }
            }
            
            // Проверка категории
            if (string.IsNullOrWhiteSpace(TextBoxCategory.Text))
            {
                errors.Add("Категория обязательна для заполнения.");
            }

            if (errors.Count > 0)
            {
                TextBlockError.Text = string.Join("\n", errors);
                TextBlockError.Visibility = Visibility.Visible;
                return false;
            }

            return true;
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

