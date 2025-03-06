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

        public async Task<Product> UpdateProduct(Product existingProduct, Product updatedProduct)
        {
            // Update product details in business logic
            existingProduct = _productBusinessLogic.UpdateProduct(existingProduct, updatedProduct);

            _context.Products.Update(existingProduct);
            await _context.SaveChangesAsync();
            return existingProduct; 
        }

        public async Task AddProduct(Product newProduct)
        {
            var existingProduct = await _context.Products.FindAsync(newProduct.ProductID);
            
            //Check if Id already exists
            if (existingProduct != null)
            {
                throw new Exception("A product with this ID already exists.");
            }

            await _context.Products.AddAsync(newProduct);
            await _context.SaveChangesAsync();
        }
    }
}
