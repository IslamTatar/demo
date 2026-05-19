using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace demo.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        [Column("order_number")]
        public int OrderNumber { get; set; }
        
        [Column("order_details")]
        public string OrderDetails { get; set; } = string.Empty;
        
        [Column("order_date")]
        public DateTime OrderDate { get; set; }
        
        [Column("delivery_date")]
        public DateTime? DeliveryDate { get; set; }
        
        [Column("pickup_point_id")]
        public int? PickupPointId { get; set; }
        
        [Column("user_full_name")]
        public string UserFullName { get; set; } = string.Empty;
        
        [Column("pickup_code")]
        public string PickupCode { get; set; } = string.Empty;
        
        [Column("status")]
        public string Status { get; set; } = string.Empty;
        
        [NotMapped]
        public PickupPoint? PickupPoint { get; set; }
    }
}