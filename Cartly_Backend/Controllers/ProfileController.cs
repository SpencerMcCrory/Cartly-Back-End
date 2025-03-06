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
    }
}
