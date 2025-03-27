using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
    }
}
