namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    public class OrderDto
    {
        public string OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public float TotalPrice { get; set; }
        public List<OrderItemDto> Items { get; set; }  // Includes purchased items
    }
}
