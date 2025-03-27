using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.EntityFrameworkCore;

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

        public async Task<string?> GetCartIdForUserAsync(string userId)
        {
            return await _cartQueries.GetCartIdForUserAsync(userId);
        }

        public async Task<Order> CompletePurchaseAsync(string cartId)
        {
            var cart = await _cartQueries.GetCartAsync(cartId);
            if (cart == null) throw new Exception("Cart not found.");

            var cartItems = await _cartQueries.GetCartItemsAsync(cartId);
            if (cartItems == null || !cartItems.Any()) throw new Exception("Cart is empty.");

            var order = _cartBusinessLogic.CompletePurchase(cart, cartItems);

            await _cartQueries.AddOrderAsync(order);
            await _cartQueries.ClearCartAsync(cartId);

            return order;
        }

    }
}
