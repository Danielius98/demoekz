using Modul_2.Data;
using Modul_2.Models;

namespace Modul_2.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Создание БД, если её нет
            context.Database.EnsureCreated();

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
                // Новые пользователи с понятными именами
                new User
                {
                    Id = 4,
                    Name = "Пользователь",
                    Login = "user",
                    Password = "user",
                    RoleId = 1
                },
                new User
                {
                    Id = 5,
                    Name = "Менеджер",
                    Login = "manager",
                    Password = "manager",
                    RoleId = 2
                },
                new User
                {
                    Id = 6,
                    Name = "Администратор",
                    Login = "admin",
                    Password = "admin",
                    RoleId = 3
                }
            };
            
            context.Users.AddRange(users);

            context.Users.AddRange(users);
            context.SaveChanges();

            // Добавление товаров
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Крыте и не забываемые",
                    Сategory = "Туфли",
                    Description = "Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый",
                    Discount = 20,
                    Price = 1000,
                    Count = 12,
                    SKU = "SKU001",
                    Unit = "шт",
                    Supplier = "ООО Поставщик 1",
                    Manufacturer = "Alessio Nesca"
                },
                new Product
                {
                    Id = 2,
                    Name = "Товар 2",
                    Сategory = "Категория 1",
                    Description = "Описание товара 2",
                    Discount = 16,
                    Price = 1200,
                    Count = 2,
                    SKU = "SKU002",
                    Unit = "шт",
                    Supplier = "ООО Поставщик 2",
                    Manufacturer = "Производитель 2"
                },
                new Product
                {
                    Id = 3,
                    Name = "Товар 3",
                    Сategory = "Категория 2",
                    Description = "Описание товара 3",
                    Discount = 16,
                    Price = 1200,
                    Count = 2,
                    SKU = "SKU003",
                    Unit = "шт",
                    Supplier = "ООО Поставщик 1",
                    Manufacturer = "Производитель 3"
                },
                new Product
                {
                    Id = 4,
                    Name = "Товар 4",
                    Сategory = "Категория 1",
                    Description = "Описание товара 4",
                    Discount = 16,
                    Price = 1200,
                    Count = 2,
                    SKU = "SKU004",
                    Unit = "шт",
                    Supplier = "ООО Поставщик 2",
                    Manufacturer = "Производитель 4"
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}

