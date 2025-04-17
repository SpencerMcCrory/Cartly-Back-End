using Cartly_Backend.Controllers;
using ModelCart = Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.EntityFrameworkCore;
using Cartly_Backend.Infrastructure.MSSQL.Models;

namespace Cartly_Backend.Infrastructure.MSSQL.Queries
{
    public class CartQueries
    {
        private readonly CartlyDbContext _context;


        public CartQueries(CartlyDbContext context)
        {
            _context = context;
        }
        public async Task<ModelCart.CartItem?> GetCartItemAsync(string cartId, string productId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.ProductID == productId && ci.CartID == cartId);
        }

        public async Task<ModelCart.Product?> GetProductAsync(string productId)
        {
            return await _context.Products.FindAsync(productId);
        }

        public async Task<ModelCart.Cart?> GetCartAsync(string cartId)
        {
            return await _context.Carts.FindAsync(cartId);
        }

        public async Task AddCartItemAsync(ModelCart.CartItem cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<string?> GetCartIdForUserAsync(string userId)
        {
            return await _context.Carts
                .Where(c => c.UserID == userId)
                .Select(c => c.CartID)
                .FirstOrDefaultAsync();
        }

        public async Task<List<CartItem>> GetCartItemsAsync(string cartId)
        {
            return await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.CartID == cartId)
                .ToListAsync();
        }

        public async Task AddOrderAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task ClearCartAsync(string cartId)
        {
            var items = _context.CartItems.Where(i => i.CartID == cartId);
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
}
