namespace Cartly_Backend.Infrastructure.MSSQL.Models
{
    public class UserProfileWithOrders
    {
        public string UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public List<OrderDto> Orders { get; set; }
    }
}
