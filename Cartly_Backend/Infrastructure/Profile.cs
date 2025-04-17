using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.Interfaces;

namespace Cartly_Backend.Infrastructure
{
    public class Profile : IProfile
    {
        private readonly ProfileQueries _queries;
        private readonly ProfileController _businessLogic;

        public Profile(ProfileQueries queries, ProfileController businessLogic)
        {
            _queries = queries;
            _businessLogic = businessLogic;
        }


        /// Fetches a user's basic profile information.

        public async Task<User> GetProfileAsync(string userId)
        {
            return await _queries.GetProfileAsync(userId);
        }


        /// Fetches the order history for a user.

        public async Task<List<Order>> GetOrderHistoryAsync(string userId)
        {
            return await _queries.GetOrderHistoryAsync(userId);
        }


        /// Fetches the user's profile along with their orders.

        public async Task<UserProfileWithOrders> GetProfileWithOrdersAsync(string userId)
        {
            var user = await _queries.GetProfileAsync(userId);
            var orders = await _queries.GetOrdersWithItemsAsync(userId);

            if (user == null) return null;

            return _businessLogic.BuildUserProfile(user, orders);
        }

        /// Updates a user's profile information and saves it in the database.
        public async Task<User> UpdateUserProfile(string userId, string fullName, string address, string phone)
        {
            var user = await _queries.GetProfileAsync(userId);
            if (user == null) return null;

            user = _businessLogic.UpdateUserProfile(user, fullName, address, phone);
            return await _queries.SaveUpdatedUserProfile(user);
        }
    }
}
