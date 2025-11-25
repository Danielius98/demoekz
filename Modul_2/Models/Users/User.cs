namespace Modul_2.Models.Users
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;

        public override string ToString()
        {
            return $"{Id} - {Login} : {Password}";
        }
    }
}
