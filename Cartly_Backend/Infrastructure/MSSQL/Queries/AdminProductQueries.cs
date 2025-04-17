using Cartly_Backend.Controllers;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Cartly_Backend.Infrastructure.MSSQL.Queries
{
    public class AdminProductQueries
    {
        private readonly CartlyDbContext _context;


        public AdminProductQueries(CartlyDbContext context)
        {
            _context = context;
        }

        public async Task<Models.Product?> FindProductById(string productId)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.ProductID == productId);
        }

        public async Task SaveProduct(Models.Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task AddProduct(Models.Product newProduct)
        {
            var existing = await _context.Products.FindAsync(newProduct.ProductID);
            if (existing != null)
                throw new Exception("A product with this ID already exists.");

            await _context.Products.AddAsync(newProduct);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Order>> GetPurchaseHistoryAsync()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
    }
}
