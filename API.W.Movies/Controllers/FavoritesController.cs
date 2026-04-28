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
    [Authorize]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ICollection<MovieDto>>> GetFavorites()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var favorites = await _favoriteService.GetFavoritesAsync(userId.Value);
            return Ok(favorites);
        }

        [HttpPost("{movieId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> AddFavorite(int movieId)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var ok = await _favoriteService.AddFavoriteAsync(userId.Value, movieId);
                return Ok(new { success = ok });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("No se encontró"))
            {
                return NotFound(new { ex.Message });
            }
        }

        [HttpDelete("{movieId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> RemoveFavorite(int movieId)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var ok = await _favoriteService.RemoveFavoriteAsync(userId.Value, movieId);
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
