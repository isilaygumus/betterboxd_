using System.Security.Claims;
using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace betterboxd_web.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "ApiUser")]
    public class WatchlistController : ControllerBase
    {
        private readonly WatchlistService _watchlist;

        public WatchlistController(WatchlistService watchlist) => _watchlist = watchlist;

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<List<WatchlistItemDtos>> Get() =>
            await _watchlist.GetAsync(UserId);

        [HttpPost("{movieId:int}")]
        public async Task<IActionResult> Add(int movieId)
        {
            var result = await _watchlist.AddAsync(UserId, movieId);

            return result switch
            {
                WatchlistResult.MovieNotFound => NotFound(new { error = "Film bulunamadı." }),
                WatchlistResult.AlreadyExists => Conflict(new { error = "Bu film zaten izleme listenizde." }),
                _ => StatusCode(201)
            };
        }

        [HttpDelete("{movieId:int}")]
        public async Task<IActionResult> Remove(int movieId)
        {
            var result = await _watchlist.RemoveAsync(UserId, movieId);

            return result == WatchlistResult.Ok
                ? NoContent()
                : NotFound(new { error = "Bu film izleme listenizde değil." });
        }
    }
