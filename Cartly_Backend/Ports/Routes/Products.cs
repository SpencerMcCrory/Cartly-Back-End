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
        private readonly ProductController _productService;
        private readonly ProductQueries _productQueries;

        public Products(ProductController productService, ProductQueries productQueries)
        {
            _productService = productService;
            _productQueries = productQueries;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productQueries.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            var product = await _productQueries.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }
    }
}
