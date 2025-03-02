namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;

    public class Category
    {
        [Key]
        public string CategoryID { get; set; }

        [Required]
        public string CategoryName { get; set; }

        public string Description { get; set; }

        // Navigation Property
        public ICollection<Product> Products { get; set; }
    }

}
