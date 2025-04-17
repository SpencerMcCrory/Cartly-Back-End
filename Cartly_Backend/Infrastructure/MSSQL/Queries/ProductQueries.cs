using Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cartly_Backend.Infrastructure.MSSQL.Queries
{
    public class ProductQueries
    {
        private readonly CartlyDbContext _context;

        public ProductQueries(CartlyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Models.Product>> GetAllProducts()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<MSSQL.Models.Product?> GetProductById(string id)
        {
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductID == id);
        }
        
        public async Task DeleteProduct(MSSQL.Models.Product product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}

