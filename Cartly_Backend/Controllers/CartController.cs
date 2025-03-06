using Cartly_Backend.Infrastructure.MSSQL.Models;

namespace Cartly_Backend.Controllers
{
    public class CartController
    {
        public CartItem ProcessCartItem(CartItem? existingCartItem, string cartId, string productId, int quantity)
        {
            if (existingCartItem != null)
            {
                // If the item exists, increase quantity
                existingCartItem.Quantity += quantity;
                return existingCartItem; 
            }
            else
            {
                // Otherwise, create a new CartItem
                return new CartItem
                {
                    CartItemID = Guid.NewGuid().ToString(), // Generate unique ID
                    CartID = cartId, // Link to CartID
                    ProductID = productId,
                    Quantity = quantity
                };
            }
        }
    }
}
