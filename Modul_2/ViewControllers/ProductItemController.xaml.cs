using Modul_2.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Modul_2.ViewControllers
{
    public partial class ProductItemController : UserControl
    {
        public ProductItemController(Product product)
        {
            InitializeComponent();
            DataContext = product;

            // Настройка скидки
            if (product.Discount > 15)
            {
                BoxDiscont.Background = new BrushConverter().ConvertFrom("#4CAF50") as SolidColorBrush;
                BoxDiscont.Visibility = Visibility.Visible;
            }
            else if (product.Discount > 0)
            {
                BoxDiscont.Background = new BrushConverter().ConvertFrom("#FF9800") as SolidColorBrush;
                BoxDiscont.Visibility = Visibility.Visible;
            }
            else
            {
                BoxDiscont.Visibility = Visibility.Collapsed;
            }

            // Настройка цены со скидкой
            if (product.Discount > 0)
            {
                BoxPrice.Foreground = Brushes.Gray;
                BoxPrice.TextDecorations.Add(TextDecorations.Strikethrough);
                
                double newPrice = product.Price * (1 - product.Discount / 100.0);
                BoxNewPrice.Text = $"{newPrice:F2} ₽";
            }
            else
            {
                BoxPrice.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
            }

            // Настройка количества
            if (product.Count == 0)
            {
                BoxCount.Foreground = Brushes.Red;
            }
            else if (product.Count < 5)
            {
                BoxCount.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9800"));
            }
        }
    }
}
