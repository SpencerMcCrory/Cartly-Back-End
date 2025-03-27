using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Queries;

namespace Cartly_Backend.Infrastructure
{
    public class Cart : ICart
    {
        private readonly CartQueries _cartQueries;
        private readonly CartController _cartBusinessLogic;

        public Cart(CartQueries cartQueries, CartController cartBusinessLogic)
        {
            _cartQueries = cartQueries;
            _cartBusinessLogic = cartBusinessLogic;
        }

        public async Task AddItemToCart(string cartId, string productId, int quantity)
        {
            var product = await _cartQueries.GetProductAsync(productId);
            var cart = await _cartQueries.GetCartAsync(cartId);
            var existingCartItem = await _cartQueries.GetCartItemAsync(cartId, productId);

            // validation + cart item generation
            var cartItem = _cartBusinessLogic.ProcessCartItem(
                cart,
                product,
                existingCartItem,
                cartId,
                productId,
                quantity
            );


            if (existingCartItem == null)
            {
                await _cartQueries.AddCartItemAsync(cartItem);
            }

            await _cartQueries.SaveChangesAsync();
        }
    }
}
