using Cartly_Backend.Infrastructure.MSSQL.Models;
using System.Collections.Generic;

namespace Cartly_Backend.Infrastructure.Interfaces
{
    public interface IProfile
    {

        Task<User> GetProfileAsync(string userId);


        Task<List<Order>> GetOrderHistoryAsync(string userId);


        Task<UserProfileWithOrders> GetProfileWithOrdersAsync(string userId);


        Task<User> UpdateUserProfile(string userId, string fullName, string address, string phone);
    }
}
