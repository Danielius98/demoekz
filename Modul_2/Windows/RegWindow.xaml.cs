using Modul_2.Data;
using Modul_2.Models;
using Modul_2.Models.Users;
using System.Linq;
using System.Windows;

namespace Modul_2.Windows
{
    public partial class RegWindow : Window
    {
        public RegWindow()
        {
            InitializeComponent();
        }

        private void ButtonSave(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(BoxLogin.Text) &&
                !string.IsNullOrWhiteSpace(BoxPass.Text) &&
                !string.IsNullOrWhiteSpace(BoxName.Text))
            {
                var existingUser = AppContext.DbContext.Users.FirstOrDefault(q => q.Login == BoxLogin.Text);

                if (existingUser != null)
                {
                    MessageBox.Show("Данный логин занят");
                }
                else
                {
                    var userRole = AppContext.DbContext.Roles.FirstOrDefault(q => q.Name == "Пользователь");
                    if (userRole == null)
                    {
                        MessageBox.Show("Ошибка: роль 'Пользователь' не найдена");
                        return;
                    }

                    var maxId = AppContext.DbContext.Users.Any() 
                        ? AppContext.DbContext.Users.Max(u => u.Id) 
                        : 0;

                    User user = new()
                    {
                        Id = maxId + 1,
                        Name = BoxName.Text,
                        Password = BoxPass.Text,
                        Login = BoxLogin.Text,
                        RoleId = userRole.Id
                    };
                    
                    AppContext.DbContext.Users.Add(user);
                    AppContext.SaveChanges();
                    DialogResult = true;
                }
            }
            else
            {
                MessageBox.Show("Не все поля заполнены");
            }
        }

        private void ButtonExit(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
