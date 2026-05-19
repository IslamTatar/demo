using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace demo.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        
        [Column("article")]
        public string Article { get; set; } = string.Empty;
        
        [Column("name")]
        public string Name { get; set; } = string.Empty;
        
        [Column("category")]
        public string Category { get; set; } = string.Empty;
        
        [Column("description")]
        public string Description { get; set; } = string.Empty;
        
        [Column("manufacturer")]
        public string Manufacturer { get; set; } = string.Empty;
        
        [Column("supplier")]
        public string Supplier { get; set; } = string.Empty;
        
        [Column("price")]
        public decimal Price { get; set; }
        
        [Column("unit")]
        public string Unit { get; set; } = "шт.";
        
        [Column("stock_quantity")]
        public int StockQuantity { get; set; }
        
        [Column("discount")]
        public decimal Discount { get; set; }
        
        [Column("photo_path")]
        public string? PhotoPath { get; set; }  // nullable тип
        
        [NotMapped]
        public decimal FinalPrice => Price - (Price * Discount / 100);
    }
}