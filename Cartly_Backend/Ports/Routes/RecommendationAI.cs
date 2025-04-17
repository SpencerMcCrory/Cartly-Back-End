using Cartly_Backend.Infrastructure.Interfaces;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cartly_Backend.Ports.Routes
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationAI : ControllerBase
    {
        private readonly IRecommendationAI _recommendationAI;

        public RecommendationAI(IRecommendationAI recommendationAI)
        {
            _recommendationAI = recommendationAI;
        }

        [HttpPost("recommend")]
        public async Task<IActionResult> Recommend([FromBody] RecommendationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UserInput))
                return BadRequest(new { error = "UserInput is required." });

            try
            {
                var result = await _recommendationAI.GetRecommendationAsync(request.UserInput);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
