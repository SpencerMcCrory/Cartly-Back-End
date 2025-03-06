using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.EntityFrameworkCore;

namespace Cartly_Backend.Infrastructure.MSSQL.Queries
{
    public class CartQueries
    {
        private readonly CartlyDbContext _context;
        private readonly CartController _cartBusinessLogic;

        public CartQueries(CartlyDbContext context, CartController cartBusinessLogic)
        {
            _context = context;
            _cartBusinessLogic = cartBusinessLogic;
        }

        public async Task AddItemToCart(string cartId, string productId, int quantity)
        {
            // ✅ Check if the Product Exists
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            // Check if the Cart Exists
            var cart = await _context.Carts.FindAsync(cartId);
            if (cart == null)
            {
                throw new Exception("Cart not found.");
            }

            // Check if the Item Already Exists in the Cart
            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.ProductID == productId && ci.CartID == cartId);

            // Update quantity or add cart item to cart
            var cartItem = _cartBusinessLogic.ProcessCartItem(existingCartItem, cartId, productId, quantity);

            if (existingCartItem == null)
            {
                await _context.CartItems.AddAsync(cartItem);
            }

            await _context.SaveChangesAsync();
        }

    }
}
