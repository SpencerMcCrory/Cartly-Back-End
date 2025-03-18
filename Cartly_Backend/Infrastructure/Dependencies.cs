using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL;
using Cartly_Backend.Infrastructure;
using Cartly_Backend.Ports.Routes;
using Microsoft.Extensions.DependencyInjection;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Cartly_Backend.Controllers;

namespace Cartly_Backend.Infrastructure
{
    public class Dependencies
    {
        public static void Configure(IServiceCollection services)
        {
            // Register Database Context
            services.AddDbContext<CartlyDbContext>();

            // Register Interfaces that will operate with Routes
            services.AddScoped<IProfile, Profile>();

            // Register Queries
            services.AddScoped<ProfileQueries>();

            //Register business Logic
            services.AddScoped<ProfileController>();
        }
    }
}
