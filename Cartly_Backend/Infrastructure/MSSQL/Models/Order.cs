namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Collections.Generic;

    public class Order
    {
        [Key]
        public string OrderID { get; set; }

        [ForeignKey("User")]
        public string UserID { get; set; }

        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public float TotalPrice { get; set; }

        // Navigation Properties
        public User User { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
        public Payment Payment { get; set; }
    }

}
