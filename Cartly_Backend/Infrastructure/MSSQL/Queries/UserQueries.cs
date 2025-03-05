using Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.EntityFrameworkCore;

namespace Cartly_Backend.Infrastructure.MSSQL.Queries
{
    public class UserQueries
    {
        private readonly CartlyDbContext _context;

        public UserQueries(CartlyDbContext context)
        {
            _context = context;
        }

        public User GetUserByEmail(string email)
        {
            return _context.Users.SingleOrDefault(user => user.Email == email);
        }

        public void CreateUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }
    }
}