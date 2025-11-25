using Microsoft.EntityFrameworkCore;
using Modul_2.Models;
using Modul_2.Models.Users;

namespace Modul_2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<NameProduct> NameProducts { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<UnitProduct> UnitProducts { get; set; }
        public DbSet<СategoryProduct> CategoryProducts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Подключение к SQLite базе данных
            optionsBuilder.UseSqlite("Data Source=app.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            // Настройка User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Login).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.RoleId).IsRequired(); // Внешний ключ обязателен
                
                entity.HasOne(u => u.Role)
                      .WithMany()
                      .HasForeignKey(u => u.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Настройка связанных сущностей
            modelBuilder.Entity<Manufacturer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<NameProduct>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<UnitProduct>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<СategoryProduct>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Description).HasColumnType("TEXT");
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                
                // Внешние ключи обязательны
                entity.Property(e => e.NameId).IsRequired();
                entity.Property(e => e.UnitId).IsRequired();
                entity.Property(e => e.SupplierId).IsRequired();
                entity.Property(e => e.ManufacturerId).IsRequired();
                entity.Property(e => e.СategoryId).IsRequired();
                
                // Настройка связей
                entity.HasOne(p => p.Name)
                      .WithMany()
                      .HasForeignKey(p => p.NameId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired();
                
                entity.HasOne(p => p.Unit)
                      .WithMany()
                      .HasForeignKey(p => p.UnitId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired();
                
                entity.HasOne(p => p.Supplier)
                      .WithMany()
                      .HasForeignKey(p => p.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired();
                
                entity.HasOne(p => p.Manufacturer)
                      .WithMany()
                      .HasForeignKey(p => p.ManufacturerId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired();
                
                entity.HasOne(p => p.Сategory)
                      .WithMany()
                      .HasForeignKey(p => p.СategoryId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired();
            });
        }
    }
}

