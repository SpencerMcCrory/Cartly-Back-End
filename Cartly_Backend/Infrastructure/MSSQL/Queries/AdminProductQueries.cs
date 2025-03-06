using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using System;

namespace Cartly_Backend.Infrastructure.MSSQL.Queries
{
    public class AdminProductQueries
    {
        private readonly CartlyDbContext _context;
        private readonly ProductController _productBusinessLogic;

        public AdminProductQueries(CartlyDbContext context, ProductController productBusinessLogic)
        {
            _context = context;
            _productBusinessLogic = productBusinessLogic;
        }

        public async Task<Product> UpdateProductAsync(Product existingProduct, Product updatedProduct)
        {
            // Update product details
            existingProduct = _productBusinessLogic.UpdateProduct(existingProduct, updatedProduct);

            _context.Products.Update(existingProduct);
            await _context.SaveChangesAsync();
            return existingProduct; 
        }     
    }
}
