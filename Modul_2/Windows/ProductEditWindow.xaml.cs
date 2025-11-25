using Modul_2.Data;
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
        private int? EditingProductId { get; set; } // Сохраняем ID редактируемого товара

        public ProductEditWindow(Product? product = null)
        {
            InitializeComponent();
            
            if (product != null)
            {
                IsEditMode = true;
                EditingProductId = product.Id; // Сохраняем ID для последующего поиска в контексте
                Product = product;
                LoadProductData();
                Title = "Редактирование товара";
            }
            else
            {
                IsEditMode = false;
                EditingProductId = null;
                Product = new Product();
                Title = "Добавление товара";
            }
        }

        private void LoadProductData()
        {
            TextBoxName.Text = Product.Name?.Name ?? string.Empty;
            TextBoxSKU.Text = string.Empty; // SKU больше не существует
            TextBoxCategory.Text = Product.Сategory?.Name ?? string.Empty;
            TextBoxDescription.Text = Product.Description;
            TextBoxManufacturer.Text = Product.Manufacturer?.Name ?? string.Empty;
            TextBoxSupplier.Text = Product.Supplier?.Name ?? string.Empty;
            TextBoxPrice.Text = Product.Price.ToString();
            TextBoxCount.Text = Product.Count.ToString();
            TextBoxDiscount.Text = Product.Discount.ToString();
            
            // Установка единицы измерения
            if (Product.Unit != null)
            {
                var unitItem = ComboBoxUnit.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                    .FirstOrDefault(item => item.Content.ToString() == Product.Unit.Name);
                if (unitItem != null)
                {
                    ComboBoxUnit.SelectedItem = unitItem;
                }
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
            var dbContext = AppContext.DbContext;
            
            try
            {
                // Обновление базовых полей
                Product.Description = TextBoxDescription.Text.Trim();
                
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
                
                // Работа с NameProduct - найти существующий или создать новый
                var nameText = TextBoxName.Text.Trim();
                if (string.IsNullOrWhiteSpace(nameText))
                {
                    MessageBox.Show("Название товара не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                var nameProduct = dbContext.NameProducts.FirstOrDefault(n => n.Name == nameText);
                if (nameProduct == null)
                {
                    var maxNameId = dbContext.NameProducts.Any() 
                        ? dbContext.NameProducts.Max(n => n.Id) 
                        : 0;
                    nameProduct = new NameProduct { Id = maxNameId + 1, Name = nameText };
                    dbContext.NameProducts.Add(nameProduct);
                    dbContext.SaveChanges(); // Сохраняем сразу, чтобы получить ID
                }
                Product.NameId = nameProduct.Id;
                
                // Работа с CategoryProduct - найти существующий или создать новый
                var categoryText = TextBoxCategory.Text.Trim();
                if (string.IsNullOrWhiteSpace(categoryText))
                {
                    MessageBox.Show("Категория не может быть пустой.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                var categoryProduct = dbContext.CategoryProducts.FirstOrDefault(c => c.Name == categoryText);
                if (categoryProduct == null)
                {
                    var maxCategoryId = dbContext.CategoryProducts.Any() 
                        ? dbContext.CategoryProducts.Max(c => c.Id) 
                        : 0;
                    categoryProduct = new СategoryProduct { Id = maxCategoryId + 1, Name = categoryText };
                    dbContext.CategoryProducts.Add(categoryProduct);
                    dbContext.SaveChanges();
                }
                Product.СategoryId = categoryProduct.Id;
                
                // Работа с Manufacturer - найти существующий или создать новый
                var manufacturerText = string.IsNullOrWhiteSpace(TextBoxManufacturer.Text) 
                    ? "Не указан" 
                    : TextBoxManufacturer.Text.Trim();
                var manufacturer = dbContext.Manufacturers.FirstOrDefault(m => m.Name == manufacturerText);
                if (manufacturer == null)
                {
                    var maxManufacturerId = dbContext.Manufacturers.Any() 
                        ? dbContext.Manufacturers.Max(m => m.Id) 
                        : 0;
                    manufacturer = new Manufacturer { Id = maxManufacturerId + 1, Name = manufacturerText };
                    dbContext.Manufacturers.Add(manufacturer);
                    dbContext.SaveChanges();
                }
                Product.ManufacturerId = manufacturer.Id;
                
                // Работа с Supplier - найти существующий или создать новый
                var supplierText = string.IsNullOrWhiteSpace(TextBoxSupplier.Text) 
                    ? "Не указан" 
                    : TextBoxSupplier.Text.Trim();
                var supplier = dbContext.Suppliers.FirstOrDefault(s => s.Name == supplierText);
                if (supplier == null)
                {
                    var maxSupplierId = dbContext.Suppliers.Any() 
                        ? dbContext.Suppliers.Max(s => s.Id) 
                        : 0;
                    supplier = new Supplier { Id = maxSupplierId + 1, Name = supplierText };
                    dbContext.Suppliers.Add(supplier);
                    dbContext.SaveChanges();
                }
                Product.SupplierId = supplier.Id;
                
                // Работа с UnitProduct - найти существующий или создать новый
                var unitName = (ComboBoxUnit.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "шт";
                var unitProduct = dbContext.UnitProducts.FirstOrDefault(u => u.Name == unitName);
                if (unitProduct == null)
                {
                    var maxUnitId = dbContext.UnitProducts.Any() 
                        ? dbContext.UnitProducts.Max(u => u.Id) 
                        : 0;
                    unitProduct = new UnitProduct { Id = maxUnitId + 1, Name = unitName };
                    dbContext.UnitProducts.Add(unitProduct);
                    dbContext.SaveChanges();
                }
                Product.UnitId = unitProduct.Id;

                // Если это новый товар, добавляем его в список
                if (!IsEditMode)
                {
                    Product.Id = dbContext.Products.Any() 
                        ? dbContext.Products.Max(p => p.Id) + 1 
                        : 1;
                    Product.ImagePath = @"../Images/Dafaults/picture.png"; 
                    
                    // Убеждаемся, что навигационные свойства не установлены (только внешние ключи)
                    Product.Name = null!;
                    Product.Сategory = null!;
                    Product.Manufacturer = null!;
                    Product.Supplier = null!;
                    Product.Unit = null!;
                    
                    dbContext.Products.Add(Product);
                }
                else
                {
                    // При обновлении получаем товар из контекста по сохраненному ID
                    if (EditingProductId.HasValue)
                    {
                        var existingProduct = dbContext.Products.Find(EditingProductId.Value);
                        if (existingProduct != null)
                        {
                            existingProduct.NameId = Product.NameId;
                            existingProduct.СategoryId = Product.СategoryId;
                            existingProduct.ManufacturerId = Product.ManufacturerId;
                            existingProduct.SupplierId = Product.SupplierId;
                            existingProduct.UnitId = Product.UnitId;
                            existingProduct.Description = Product.Description;
                            existingProduct.Price = Product.Price;
                            existingProduct.Count = Product.Count;
                            existingProduct.Discount = Product.Discount;
                        }
                        else
                        {
                            MessageBox.Show("Товар не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                }

                // Сохраняем все изменения одним вызовом
                dbContext.SaveChanges();
                
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении товара: {ex.Message}\n\nДетали: {ex.InnerException?.Message}", 
                    "Ошибка сохранения", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error);
            }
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

