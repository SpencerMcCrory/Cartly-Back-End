namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text.Json.Serialization;

    public class CartItem
    {
        [Key]
        public string CartItemID { get; set; }

        [ForeignKey("Cart")]
        public string CartID { get; set; }

        [ForeignKey("Product")]
        public string ProductID { get; set; }

        public int Quantity { get; set; }

        // Navigation Properties
        [JsonIgnore]
        public Cart? Cart { get; set; }
        [JsonIgnore]
        public Product? Product { get; set; }
    }

}
