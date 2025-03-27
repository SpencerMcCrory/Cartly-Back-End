namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text.Json.Serialization;

    public class OrderItem
    {
        [Key]
        public string OrderItemID { get; set; }

        [ForeignKey("Order")]
        public string OrderID { get; set; }

        [ForeignKey("Product")]
        public string ProductID { get; set; }

        public int Quantity { get; set; }
        public float PriceAtPurchase { get; set; }

        // Navigation Properties
        [JsonIgnore]
        public Order Order { get; set; }
        public Product Product { get; set; }
    }

}
