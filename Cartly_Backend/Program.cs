using Cartly_Backend.Infrastructure.MSSQL;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Cartly_Backend.Controllers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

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

// Register CartlyDbContext
builder.Services.AddDbContext<CartlyDbContext>(options =>
    options.UseSqlServer(connectionString));


// Register Business Logic and Queries
builder.Services.AddScoped<ProductController>();  
builder.Services.AddScoped<ProductQueries>();
builder.Services.AddScoped<AdminProductQueries>();
builder.Services.AddScoped<CartController>();
builder.Services.AddScoped<CartQueries>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
