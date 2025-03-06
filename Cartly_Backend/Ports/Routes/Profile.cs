using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cartly_Backend.Ports.Routes
{
    [Route("api/[controller]")]
    [ApiController]
    public class Profile : ControllerBase
    {
        private readonly ProfileQueries _profileQueries;
        public Profile(ProfileQueries profileQueries)
        {
            _profileQueries = profileQueries;
        }

        [HttpPut("edit/{userId}")]
        public async Task<IActionResult> UpdateUserProfile(string userId, [FromBody] User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _profileQueries.UpdateUserProfile(userId, user.Name, user.Address, user.Phone);
                return Ok(new { message = "User profile updated successfully!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserProfile(string userId)
        {
            var userProfile = await _profileQueries.GetUserProfile(userId);
            if (userProfile == null)
            {
                return NotFound(new { error = "User not found." });
            }
            return Ok(userProfile);
        }
    }
}
