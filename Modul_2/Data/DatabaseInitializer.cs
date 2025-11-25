using Modul_2.Data;
using Modul_2.Models;
using Modul_2.Models.Users;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Modul_2.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Проверка существования всех необходимых таблиц
            bool needsRecreation = false;
            try
            {
                // Проверяем наличие ключевых таблиц новой схемы
                var connection = context.Database.GetDbConnection();
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='NameProducts';";
                var result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    needsRecreation = true;
                }
                connection.Close();
            }
            catch
            {
                needsRecreation = true;
            }

            // Если таблицы отсутствуют или схема не соответствует, пересоздаем БД
            if (needsRecreation)
            {
                try
                {
                    context.Database.EnsureDeleted();
                }
                catch { }
                context.Database.EnsureCreated();
            }
            else
            {
                // Просто убеждаемся, что БД создана
                context.Database.EnsureCreated();
            }

            // Проверка, есть ли уже данные
            if (context.Roles.Any())
            {
                return; // БД уже инициализирована
            }

            // Добавление ролей
            var roles = new List<Role>
            {
                new Role { Id = 1, Name = "Пользователь" },
                new Role { Id = 2, Name = "Менеджер" },
                new Role { Id = 3, Name = "Админ" }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();

            // Добавление пользователей
            var users = new List<User>
            {
                new User
                {
                    Id = 1,
                    Name = "1",
                    Login = "1",
                    Password = "1",
                    RoleId = 1
                },
                new User
                {
                    Id = 2,
                    Name = "2",
                    Login = "2",
                    Password = "2",
                    RoleId = 2
                },
                new User
                {
                    Id = 3,
                    Name = "3",
                    Login = "3",
                    Password = "3",
                    RoleId = 3
                },
               
           
            };
            
            context.Users.AddRange(users);
            context.SaveChanges();

            // Добавление товаров
            var products = new List<Product>
            {
                // Товары будут добавлены позже, так как требуют создания связанных объектов
                // Временная заглушка - товары можно добавить через интерфейс
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}

