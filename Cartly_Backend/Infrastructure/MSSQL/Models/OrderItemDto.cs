namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    public class OrderItemDto
    {
        public string ItemId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public float Price { get; set; }
    }
}
