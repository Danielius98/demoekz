using Modul_2.Data;
using Modul_2.Models.Users;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;

namespace Modul_2.Windows
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
            try
            {
                // Инициализируем БД при первом обращении к AppContext.DbContext
                // Это гарантирует, что база данных создана и заполнена начальными данными
                _ = AppContext.DbContext;
            }
            catch (System.Exception ex)
            {
                // Если произошла ошибка при инициализации БД, показываем сообщение
                MessageBox.Show($"Ошибка при инициализации базы данных: {ex.Message}\n\nДетали: {ex.InnerException?.Message}", 
                    "Ошибка инициализации", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error);
            }
        }
        
        private void ButtonAuth(object sender, RoutedEventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(BoxLogin.Text) &&
                !string.IsNullOrWhiteSpace(BoxPass.Text))
            {
                // Используем AppContext.DbContext с правильной инициализацией
                User? user = AppContext.DbContext.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(q => q.Login == BoxLogin.Text &&
                    q.Password == BoxPass.Text);
                if (user != null)
                {
                    MainWindow main = new MainWindow(user);
                    main.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Пользователь не найден");
                }
            }
            else
            {
                MessageBox.Show("Не все поля заполнены");
            }
        }

        private void ButtonReg(object sender, RoutedEventArgs e)
        {
            RegWindow regWindow = new RegWindow();

            regWindow.ShowDialog();

            if(regWindow.DialogResult == true)
            {
                BoxLogin.Text = regWindow.BoxLogin.Text;
                BoxPass.Text = regWindow.BoxPass.Text;
            }
            else
            {
                //todo
            }
        }

        private void ButtonGuest(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}
