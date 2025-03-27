using Microsoft.AspNetCore.Mvc;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace Cartly_Backend.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthQueries _authQueries;
        private readonly IConfiguration _config;

        public AuthController(AuthQueries authQueries, IConfiguration config)
        {
            _authQueries = authQueries;
            _config = config;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDto login)
        {
            // Check for hardcoded admin credentials
            if (login.Email == "admin@cartly.com" && login.Password == "Admin@123")
            {
                var adminUser = new User
                {
                    UserID = "admin-123",  // Fake ID for token
                    Email = login.Email,
                    Role = "Admin"
                };

                var token = GenerateJwtToken(adminUser);
                return Ok(new { token, user = adminUser }); // Return both token and user info
            }

            // Check the database for a user
            var user = _authQueries.GetUserByEmail(login.Email);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            if (!BCrypt.Net.BCrypt.Verify(login.Password, user.Password))
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            var userToken = GenerateJwtToken(user);
            return Ok(new { token = userToken, user }); // Return both token and user info
        }
        
        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if email already exists
            var existingUser =_authQueries.GetUserByEmail(registerDto.Email);
            
            if (existingUser != null)
                return BadRequest(new { message = "Email already registered." });

            // Hash password
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            // Create user
            var newUser = new User
            {
                UserID = Guid.NewGuid().ToString(), 
                Name = registerDto.FullName,
                Email = registerDto.Email,
                Password = hashedPassword,
                Role = "User"
            };
            
            _authQueries.CreateUser(newUser);
            
            return Ok(new { message = "User registered successfully." });
        }




        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.UserID)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _config["Jwt:Issuer"],
                _config["Jwt:Issuer"],
                claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}