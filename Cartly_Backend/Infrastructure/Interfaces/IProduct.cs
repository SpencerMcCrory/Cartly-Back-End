
namespace Cartly_Backend.Infrastructure.Interfaces
{
    public interface IProduct
    {
        Task<IEnumerable<MSSQL.Models.Product>> GetAllProductsAsync();
        Task<MSSQL.Models.Product?> GetProductByIdAsync(string productId);
        Task<bool> DeleteProductAsync(string productId);
        Task AddProductAsync(MSSQL.Models.Product newProduct);
        Task<MSSQL.Models.Product?> UpdateProductAsync(string productId, MSSQL.Models.Product updatedProduct);
    }
}
