using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL;
using Cartly_Backend.Infrastructure;
using Cartly_Backend.Ports.Routes;
using Microsoft.Extensions.DependencyInjection;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Cartly_Backend.Controllers;
using Microsoft.EntityFrameworkCore;
using Cartly_Backend.Infrastructure.Gemini;

namespace Cartly_Backend.Infrastructure
{
    public class Dependencies
    {
        public static void Configure(IServiceCollection services, IConfiguration config)
        {

            // Retrieve the connection string from appsettings
            var connectionString = config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                connectionString = "Server=tcp:mahir.database.windows.net,1433;Initial Catalog=Cartly02;Persist Security Info=False;User ID=Mahir;Password=Remon@009;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            }

            // Register Database Context
            services.AddDbContext<CartlyDbContext>(options => options.UseSqlServer(connectionString));

            // Register Interfaces that will operate with Routes
            services.AddScoped<IProfile, Profile>();
            services.AddScoped<ICart, Cart>();
            services.AddScoped<IProduct, Product>();

            // Register Queries
            services.AddScoped<ProfileQueries>();
            services.AddScoped<CartQueries>();
            services.AddScoped<AdminProductQueries>();
            services.AddScoped<ProductQueries>();
            services.AddScoped<AuthQueries>();

            //Register business Logic
            services.AddScoped<ProfileController>();
            services.AddScoped<CartController>();
            services.AddScoped<ProductController>();

            //Gemini
            services.Configure<GeminiConfig>(config.GetSection("Gemini"));
            services.AddHttpClient<IRecommendationAI, RecommendationAI>();


        }
    }
}
