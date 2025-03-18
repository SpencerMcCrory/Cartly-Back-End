using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cartly_Backend.Ports.Routes
{
    [Route("api/[controller]")]
    [ApiController]
    public class Profile : ControllerBase
    {

        private readonly IProfile _profile;
        public Profile(IProfile profile)
        {
            _profile = profile;
        }

        [HttpPut("edit/{userId}")]
        public async Task<IActionResult> UpdateUserProfileAsync(string userId, [FromBody] User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedUser = await _profile.UpdateUserProfile(userId, user.Name, user.Address, user.Phone);
                return Ok(new { message = "User profile updated successfully!", updatedUser });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserProfileAsync(string userId)
        {
            var userProfile = await _profile.GetProfileAsync(userId);
            if (userProfile == null)
            {
                return NotFound(new { error = "User not found." });
            }
            return Ok(userProfile);
        }

        [HttpGet]
        public async Task<IActionResult> GetProfileWithOrdersAsync([FromQuery] string userId)
        {
            var profile = await _profile.GetProfileWithOrdersAsync(userId);

            if (profile == null)
                return NotFound("User not found.");

            return Ok(profile);
        }
    }
}
