using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cartly_Backend.Ports.Routes
{
    [Route("api/admin/products")]
    [ApiController]
    //[Authorize(Roles = "Admin")] // Only admin role have access
    public class AdminProducts : ControllerBase
    {
        private readonly IProduct _productService;
        private readonly AdminProductQueries _adminProductQueries;

        public AdminProducts(IProduct productService, AdminProductQueries adminProductQueries)
        {
            _productService = productService;
            _adminProductQueries = adminProductQueries;
        }

        [HttpPut("edit/{id}")]
        public async Task<IActionResult> EditProduct(string id, [FromBody] Product updatedProduct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _productService.UpdateProductAsync(id, updatedProduct);
                if (updated == null)
                    return NotFound("Product not found.");

                return Ok(new { message = "Product updated successfully!", product = updated });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error updating product: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Product newProduct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _productService.AddProductAsync(newProduct);
                return StatusCode(201, new { message = "Product created successfully!", product = newProduct });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error creating product: " + ex.Message });
            }
        }

        [HttpGet("purchase-history")]
        public async Task<IActionResult> GetPurchaseHistory()
        {
            var purchaseHistory = await _adminProductQueries.GetPurchaseHistoryAsync();
            return Ok(purchaseHistory);
        }
    }

}
