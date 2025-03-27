using Cartly_Backend.Infrastructure.MSSQL.Models;

namespace Cartly_Backend.Controllers
{
    public class CartController
    {
        public CartItem ProcessCartItem(Cart? cart, Product? product, CartItem? existingCartItem, string cartId, string productId, int quantity)
        {
            if (product == null)
                throw new Exception("Product not found.");

            if (cart == null)
                throw new Exception("Cart not found.");

            if (quantity <= 0)
                throw new Exception("Quantity must be greater than 0.");

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += quantity;
                return existingCartItem;
            }

            return new CartItem
            {
                CartItemID = Guid.NewGuid().ToString(),
                CartID = cartId,
                ProductID = productId,
                Quantity = quantity
            };
        }

        public Order CompletePurchase(Cart cart, List<CartItem> items)
        {
            if (items == null || !items.Any())
                throw new Exception("Cart is empty.");

            return new Order
            {
                OrderID = Guid.NewGuid().ToString(),
                UserID = cart.UserID,
                OrderDate = DateTime.UtcNow,
                TotalPrice = items.Sum(i => i.Quantity * (i.Product?.Price ?? 0)),
                OrderItems = items.Select(i => new OrderItem
                {
                    OrderItemID = Guid.NewGuid().ToString(),
                    ProductID = i.ProductID,
                    Quantity = i.Quantity,
                    PriceAtPurchase = i.Product?.Price ?? 0
                }).ToList()
            };
        }


    }
}
