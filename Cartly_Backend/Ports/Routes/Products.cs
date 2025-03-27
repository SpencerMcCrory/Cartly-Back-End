using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Cartly_Backend.Ports
{
    [Route("api/products")]
    [ApiController]
    public class Products : ControllerBase
    {
        private readonly ProductQueries _productQueries;

        public Products(ProductQueries productQueries)
        {
            _productQueries = productQueries;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productQueries.GetAllProducts();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            var product = await _productQueries.GetProductById(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            var product = await _productQueries.GetProductById(id);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            // Call your business logic to delete the product
            await _productQueries.DeleteProduct(product);

            return Ok("Product deleted successfully.");
        }
    }
}
