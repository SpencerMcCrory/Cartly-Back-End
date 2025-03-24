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

// Configure the appsettings and environment variables
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Retrieve the connection string from appsettings
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Database connection string is missing.");
}

// Register DbContext with SQL Server connection
builder.Services.AddDbContext<CartlyDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register Queries with Scoped lifetime
builder.Services.AddScoped<ProductQueries>();
builder.Services.AddScoped<AuthQueries>();
builder.Services.AddScoped<AdminProductQueries>();
builder.Services.AddScoped<CartQueries>();

// Register Business Logic services (Controllers)
builder.Services.AddScoped<ProductController>();
builder.Services.AddScoped<CartController>();

// Propery dependency injection
// Register dependencies
Dependencies.Configure(builder.Services);

// Register MVC Controllers
builder.Services.AddControllers();

// Configure Swagger/OpenAPI for API documentation
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = Path.Combine(AppContext.BaseDirectory, "Cartly_Backend.xml");
    c.IncludeXmlComments(xmlFile);
});


// Configure JWT Authentication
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

// Enable Authorization services
builder.Services.AddAuthorization();


var allowedOrigins = builder.Configuration.GetValue<string>("allowedOrigins")!.Split(",");

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod(); 
    });
});


var app = builder.Build();



// Configure the HTTP request pipeline for Development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection(); // Enforce HTTPS

app.UseCors();

app.UseAuthentication(); // Add authentication middleware
app.UseAuthorization();  // Add authorization middleware

app.MapControllers(); // Map API controllers

app.Run(); // Run the app
