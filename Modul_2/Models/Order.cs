using Modul_2.Models.Users;

namespace Modul_2.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string ARC { get; set; } = string.Empty;
        public DateOnly DataOrder { get; set; }
        public DateTime DataDelevery { get; set; }
        public PickPoint PickPoint { get; set; } = null!;
        public User User { get; set; } = null!;
        public int Key { get; set; }
        public StatusOrder Status { get; set; } = null!;
    }
}
