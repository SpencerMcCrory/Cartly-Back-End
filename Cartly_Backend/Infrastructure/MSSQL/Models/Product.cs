namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Collections.Generic;

    public class Product
    {
        [Key]
        public string ProductID { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }
        public float Price { get; set; }
        public int Stock { get; set; }

        [ForeignKey("Category")]
        public string CategoryID { get; set; }

        public string ImageURL { get; set; }

        // Navigation Properties
        public Category Category { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
    }

}
