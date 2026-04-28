using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.W.Movies.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingsController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingsController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [HttpGet("movie/{movieId:int}")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<MovieRatingSummaryDto>> GetSummary(int movieId)
        {
            var userId = GetUserId();
            var summary = await _ratingService.GetSummaryAsync(movieId, userId);
            return Ok(summary);
        }

        [HttpPut("movie/{movieId:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MovieRatingSummaryDto>> Upsert(int movieId, [FromBody] RatingUpsertDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var summary = await _ratingService.UpsertAsync(userId.Value, movieId, dto.Stars);
                return Ok(summary);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("No se encontró"))
            {
                return NotFound(new { ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpDelete("movie/{movieId:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int movieId)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var ok = await _ratingService.DeleteAsync(userId.Value, movieId);
                return Ok(new { success = ok });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        private int? GetUserId()
        {
            var raw = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                   ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(raw, out var id) ? id : null;
        }
    }
}
