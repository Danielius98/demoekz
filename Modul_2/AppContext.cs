using Modul_2.Data;
using Modul_2.Models;
using Modul_2.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace Modul_2
{
    public static class AppContext
    {
        private static ApplicationDbContext? _context;
        
        public static ApplicationDbContext DbContext
        {
            get
            {
                if (_context == null)
                {
                    _context = new ApplicationDbContext();
                    DatabaseInitializer.Initialize(_context);
                }
                return _context;
            }
        }

        public static List<Role> Roles => DbContext.Roles.AsNoTracking().ToList();
        
        public static List<User> Users => DbContext.Users
            .Include(u => u.Role)
            .AsNoTracking()
            .ToList();
        
        public static List<Product> Products => DbContext.Products
            .Include(p => p.Name)
            .Include(p => p.Сategory)
            .Include(p => p.Manufacturer)
            .Include(p => p.Supplier)
            .Include(p => p.Unit)
            .AsNoTracking()
            .ToList();

        public static void SaveChanges()
        {
            DbContext.SaveChanges();
        }
    }
}
