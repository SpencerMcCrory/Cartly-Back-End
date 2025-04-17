namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Payment
    {
        [Key]
        public string PaymentID { get; set; }

        [ForeignKey("Order")]
        public string OrderID { get; set; }

        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public float PaymentAmount { get; set; }
        public string PaymentStatus { get; set; }

        // Navigation Property
        public Order Order { get; set; }
    }

}
