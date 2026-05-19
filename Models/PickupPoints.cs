using System.ComponentModel.DataAnnotations.Schema;

namespace demo.Models
{
    public class PickupPoint
    {
        public int Id { get; set; }
        
        [Column("address")]
        public string Address { get; set; } = string.Empty;
    }
}