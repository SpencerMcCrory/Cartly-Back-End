using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Cartly_Backend.Infrastructure.MSSQL;

namespace Cartly_Backend.Controllers
{
    public class ProductController
    {
        public float ApplyDiscount(float price, float discountPercentage)
        {
            if (discountPercentage < 0 || discountPercentage > 100)
                throw new ArgumentException("Discount percentage must be between 0 and 100.");

            return price - (price * discountPercentage / 100);
        }
    }
}
