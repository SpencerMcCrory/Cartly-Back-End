using Cartly_Backend.Controllers;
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
        private readonly AdminProductQueries _adminProductQueries;
        private readonly ProductQueries _productQueries;

        public AdminProducts(AdminProductQueries adminProductQueries, ProductQueries productQueries)
        {
            _adminProductQueries = adminProductQueries;
            _productQueries = productQueries;

        }

        [HttpPut("edit/{id}")]
        public async Task<IActionResult> EditProduct(string id, [FromBody] Product updatedProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingProduct = await _productQueries.GetProductById(id);
            if (existingProduct == null)
            {
                return NotFound("Product not found.");
            }

            try
            {
                var updated = await _adminProductQueries.UpdateProduct(existingProduct, updatedProduct);
                return Ok(new { message = "Product updated successfully!", product = updated });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error updating product: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Product newProduct)
        {
            // Validate the request
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Add the product to the database
                await _adminProductQueries.AddProduct(newProduct);

                return StatusCode(201, new { message = "Product created successfully!", product = newProduct });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error creating product: " + ex.Message);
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
