using System.Text;
using Cartly_Backend.Infrastructure.MSSQL;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using Cartly_Backend.Controllers;

using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Cartly_Backend.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Get the current environment (Development, Production, or Testing)
var environment = builder.Environment.EnvironmentName;

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables(); // Load additional environment variables

// Get the connection string from appsettings
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Database connection string is missing.");
}

// Register DbContext
builder.Services.AddDbContext<CartlyDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register Queries
builder.Services.AddScoped<ProductQueries>();  
builder.Services.AddScoped<AuthQueries>();
builder.Services.AddScoped<ProductQueries>();
builder.Services.AddScoped<AdminProductQueries>();
builder.Services.AddScoped<CartQueries>();




// Register Business Logic services
builder.Services.AddScoped<ProductController>();  
builder.Services.AddScoped<CartController>();

// Propery dependency injection
// Register dependencies
Dependencies.Configure(builder.Services);



builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();  // ✅ Moved here after `app` is built
app.UseAuthorization();

app.MapControllers();

app.Run();
