using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.EntityFrameworkCore;
namespace Cartly_Backend.Infrastructure.MSSQL.Queries
{
    public class ProfileQueries
    {
        private readonly CartlyDbContext _context;
        private readonly ProfileController _profileBusinessLogic;

        public ProfileQueries(CartlyDbContext context, ProfileController profileBusinessLogic)
        {
            _context = context;
            _profileBusinessLogic = profileBusinessLogic;
        }


        public async Task UpdateUserProfile(string userId, string fullName, string address, string phone)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            // Update entity using Business Logic Layer
            var updatedUserProfile = _profileBusinessLogic.UpdateUserProfile(user, fullName, address, phone);


            _context.Users.Update(updatedUserProfile);
            await _context.SaveChangesAsync();
        }

        public async Task<User> GetUserProfile(string userId)
        {
            var user = await _context.Users
                .Include(u => u.Orders)
                    .ThenInclude(o => o.Payment) // Ensures Payment method is included
                .Where(u => u.UserID == userId)
                .FirstOrDefaultAsync();

            if (user == null) return null;

            // Ensure Orders are explicitly included in the response
            user.Orders = await _context.Orders
                .Where(o => o.UserID == userId)
                .Include(o => o.Payment) // Includes Payment details
                .ToListAsync();

            return user;
        }


    }
}
