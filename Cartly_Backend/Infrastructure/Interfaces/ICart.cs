using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;

namespace Cartly_Backend.Infrastructure.Interfaces
{
    public interface ICart
    {
        public Task AddItemToCart(string cartId, string productId, int quantity);
        public Task<Order> CompletePurchaseAsync(string cartId);

        public Task<string?> GetCartIdForUserAsync(string userId);
    }
}
