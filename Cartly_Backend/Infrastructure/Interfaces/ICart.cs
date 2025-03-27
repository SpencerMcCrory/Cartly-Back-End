namespace Cartly_Backend.Infrastructure.Interfaces
{
    public interface ICart
    {
        public Task AddItemToCart(string cartId, string productId, int quantity);
    }
}
