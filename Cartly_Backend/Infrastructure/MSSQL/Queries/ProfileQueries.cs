using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.EntityFrameworkCore;
namespace Cartly_Backend.Infrastructure.MSSQL.Queries
{
    public class ProfileQueries
    {
        private readonly CartlyDbContext _context;

        public ProfileQueries(CartlyDbContext context)
        {
            _context = context;
        }



        /// Fetches a user's profile along with their orders and payment details.
        public async Task<User> GetUserProfileAsync(string userId)
        {
            return await _context.Users
                .Include(u => u.Orders)
                    .ThenInclude(o => o.Payment) 
                .FirstOrDefaultAsync(u => u.UserID == userId);
        }

        /// Fetches a user's basic profile information.
        public async Task<User> GetProfileAsync(string userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserID == userId);
        }

        /// Fetches the user's order history.
        public async Task<List<Order>> GetOrderHistoryAsync(string userId)
        {
            return await _context.Orders
                .Where(o => o.UserID == userId)
                .AsNoTracking()
                .ToListAsync();
        }

        /// Fetches all orders along with purchased items for a user.
        public async Task<List<OrderDto>> GetOrdersWithItemsAsync(string userId)
        {
            return await _context.Orders
                .Where(o => o.UserID == userId)
                .AsNoTracking()
                .Select(o => new OrderDto
                {
                    OrderId = o.OrderID,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    TotalPrice = o.TotalPrice,
                    PaymentMethod = o.Payment.PaymentMethod,
                    Items = _context.OrderItems
                        .Where(i => i.OrderID == o.OrderID)
                        .Select(i => new OrderItemDto
                        {
                            ItemId = i.OrderItemID,
                            ProductName = i.Product.Name,
                            Quantity = i.Quantity,
                            Price = i.PriceAtPurchase
                        }).ToList()
                }).ToListAsync();
        }

        /// Saves an updated user profile back to the database.
        public async Task<User> SaveUpdatedUserProfile(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }


    }
}
