using System.ComponentModel.DataAnnotations.Schema;

namespace demo.Models
{
    public class OrderProduct
    {
        public int Id { get; set; }
        
        [Column("order_id")]
        public int OrderId { get; set; }
        
        [Column("product_id")]
        public int ProductId { get; set; }
        
        [Column("quantity")]
        public int Quantity { get; set; }
        
        [NotMapped]
        public Order? Order { get; set; }
        
        [NotMapped]
        public Product? Product { get; set; }
    }
}