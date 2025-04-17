using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Cartly_Backend.Ports
{
    [Route("api/products")]
    [ApiController]
    public class Products : ControllerBase
    {
        private readonly IProduct _productService;

        public Products(IProduct productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            var success = await _productService.DeleteProductAsync(id);
            if (!success) return NotFound("Product not found.");
            return Ok("Product deleted successfully.");
        }
    }
}
