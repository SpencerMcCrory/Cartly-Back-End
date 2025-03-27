using Cartly_Backend.Infrastructure.MSSQL.Models;

namespace Cartly_Backend.Controllers
{
    public class ProfileController
    {
        public User UpdateUserProfile(User userInfo, string fullName, string address, string phone)
        {
            userInfo.Name = fullName;
            userInfo.Phone = phone;
            userInfo.Address = address;
            return userInfo;
        }

        public UserProfileWithOrders BuildUserProfile(User user, List<OrderDto> orders)
        {
            return new UserProfileWithOrders
            {
                UserId = user.UserID,
                Username = user.Name,
                Email = user.Email,
                FullName = user.Name,
                Address = user.Address,
                PhoneNumber = user.Phone,
                Orders = orders
            };
        }

    }
}
