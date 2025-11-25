namespace Modul_2.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        // Внешние ключи
        public int NameId { get; set; }
        public int UnitId { get; set; }
        public int SupplierId { get; set; }
        public int ManufacturerId { get; set; }
        public int СategoryId { get; set; }
        
        // Навигационные свойства
        public NameProduct Name { get; set; } = null!;
        public UnitProduct Unit { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;
        public Manufacturer Manufacturer { get; set; } = null!;
        public СategoryProduct Сategory { get; set; } = null!;
        
        public double Price { get; set; } = 0.0;
        public int Discount { get; set; } = 0;
        public int Count { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = @"../Images/Dafaults/picture.png";
        
        public override string ToString()
        {
            return $"{Id} - {Name?.Name ?? "N/A"} - {Price}";
        }
    }
}
