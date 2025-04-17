using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;

namespace Cartly_Backend.Infrastructure
{
    public class Product : IProduct
    {
        private readonly ProductQueries _productQueries;
        private readonly AdminProductQueries _adminProductQueries;
        private readonly ProductController _productLogic;

        public Product(ProductQueries productQueries, AdminProductQueries adminProductQueries, ProductController productLogic)
        {
            _productQueries = productQueries;
            _adminProductQueries = adminProductQueries;
            _productLogic = productLogic;
        }

        public async Task<IEnumerable<MSSQL.Models.Product>> GetAllProductsAsync()
        {
            return await _productQueries.GetAllProducts();
        }

        public async Task<MSSQL.Models.Product?> GetProductByIdAsync(string productId)
        {
            return await _productQueries.GetProductById(productId);
        }

        public async Task<bool> DeleteProductAsync(string productId)
        {
            var product = await _productQueries.GetProductById(productId);
            if (product == null) return false;

            await _productQueries.DeleteProduct(product);
            return true;
        }

        public async Task<MSSQL.Models.Product?> UpdateProductAsync(string productId, MSSQL.Models.Product updatedProduct)
        {
            var existing = await _adminProductQueries.FindProductById(productId);
            if (existing == null) return null;

            var result = _productLogic.UpdateProduct(existing, updatedProduct);
            await _adminProductQueries.SaveProduct(result);
            return result;
        }

        public async Task AddProductAsync(MSSQL.Models.Product newProduct)
        {
            await _adminProductQueries.AddProduct(newProduct);
        }
    }
}

