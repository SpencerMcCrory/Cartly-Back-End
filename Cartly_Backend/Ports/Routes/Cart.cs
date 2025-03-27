using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Cartly_Backend.Ports.Routes
{
    [Route("api/[controller]")]
    [ApiController]
    public class Cart : ControllerBase
    {

        private readonly ICart _cart;
        public Cart(ICart cart)
        {
            _cart = cart;
        }


        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] CartItem newCartItem)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // call AddItemToCart
                await _cart.AddItemToCart(newCartItem.CartID, newCartItem.ProductID, newCartItem.Quantity);

                return Ok(new { message = "Item added to cart successfully!", cartItem = newCartItem });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error adding item to cart: " + ex.Message);
            }
        }

        //logged in user check out
        [Authorize]
        [HttpPost("checkout")]
        public async Task<IActionResult> CompletePurchase()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var cartId = await _cart.GetCartIdForUserAsync(userId);
                if (string.IsNullOrEmpty(cartId))
                    return NotFound("No active cart found for this user.");

                var order = await _cart.CompletePurchaseAsync(cartId);
                return Ok(new { message = "Purchase completed!", order });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        //check out without user jwt validation
        [HttpPost("checkout-guest")]
        public async Task<IActionResult> CompletePurchase([FromBody] string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(new { error = "User ID is required." });

            try
            {
                var cartId = await _cart.GetCartIdForUserAsync(userId);
                if (string.IsNullOrEmpty(cartId))
                    return NotFound(new { error = "No active cart found for this user." });

                var order = await _cart.CompletePurchaseAsync(cartId);
                return Ok(new { message = "Purchase completed!", order });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
