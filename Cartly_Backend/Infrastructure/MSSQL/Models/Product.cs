namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class Product
    {
        [Key]
        public string ProductID { get; set; }

        [Required(ErrorMessage = "The Name field is required.")]
        public string Name { get; set; }

        [MaxLength(500, ErrorMessage = "The Description cannot exceed 500 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "The Price field is required.")]
        [Range(0.00, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public float Price { get; set; }

        [Required(ErrorMessage = "The Stock field is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]    
        public int Stock { get; set; }

        [ForeignKey("Category")]
        [Required(ErrorMessage = "Category Id field required.")]
        public string CategoryID { get; set; }

        [Required(ErrorMessage = "The ImageURL field is required.")]
        [Url(ErrorMessage = "The ImageURL must be a valid URL.")]
        public string ImageURL { get; set; }

        // Navigation Properties
        [JsonIgnore]
        public Category? Category { get; set; }

        [JsonIgnore]
        public ICollection<OrderItem>? OrderItems { get; set; } = new List<OrderItem>();

        [JsonIgnore]
        public ICollection<CartItem>? CartItems { get; set; } = new List<CartItem>();
    }

}
