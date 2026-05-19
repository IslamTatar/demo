using System.ComponentModel.DataAnnotations.Schema;

namespace demo.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Column("role")]
        public string Role { get; set; } = string.Empty;
        
        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;
        
        [Column("login")]
        public string Login { get; set; } = string.Empty;
        
        [Column("password")]
        public string Password { get; set; } = string.Empty;
    }
}