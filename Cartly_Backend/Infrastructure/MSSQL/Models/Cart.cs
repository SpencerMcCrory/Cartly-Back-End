namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class Cart
    {
        [Key]
        public string CartID { get; set; }

        [ForeignKey("User")]
        public string UserID { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation Properties
        [JsonIgnore]
        public User User { get; set; }
        [JsonIgnore]
        public ICollection<CartItem> CartItems { get; set; }
    }

}
