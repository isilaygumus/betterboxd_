using System.Security.Claims;
using betterboxd_web.Data;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Controllers;

// Giriş yapmış kullanıcının bir filmle ilişkisi: izlendi ve favori (mobil film detayı).
// Kurallar ve mesajlar web'deki film sayfasıyla aynı.
[ApiController]
[Route("api/me/movies/{movieId:int}")]
[Authorize(Policy = "ApiUser")]
public class MyMoviesController : ControllerBase
{
    private readonly BetterboxdContext _context;
    private readonly FavoriteService _favorites;
    private readonly WatchedService _watched;
    private readonly WatchlistService _watchlist;

    public MyMoviesController(BetterboxdContext context, FavoriteService favorites,
        WatchedService watched, WatchlistService watchlist)
    {
        _context = context;
        _favorites = favorites;
        _watched = watched;
        _watchlist = watchlist;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private Task<bool> MovieExists(int movieId) => _context.Movies.AnyAsync(m => m.Id == movieId);

    private Task<bool> HasReview(int movieId) =>
        _context.Reviews.AnyAsync(r => r.MovieId == movieId && r.UserId == UserId);

    // GET api/me/movies/5: düğmelerin durumu
    [HttpGet]
    public async Task<IActionResult> GetStatus(int movieId)
    {
        if (!await MovieExists(movieId)) return NotFound(new { error = "Film bulunamadı." });

        var userId = UserId;
        var hasReview = await HasReview(movieId);
        var isFavorite = await _favorites.ContainsAsync(userId, movieId);

        return Ok(new
        {
            // Yorum yazılan film de izlenmiş sayılır
            IsWatched = hasReview || await _watched.IsMarkedAsync(userId, movieId),
            HasReview = hasReview,
            IsFavorite = isFavorite,
            FavoritesFull = !isFavorite && await _favorites.CountAsync(userId) >= FavoriteService.MaxFavorites,
            InWatchlist = (await _watchlist.GetAsync(userId)).Any(w => w.MovieId == movieId),
            InAnyList = await _context.ListMovies.AnyAsync(lm => lm.MovieId == movieId && lm.MovieList.UserId == userId)
        });
    }

    // POST api/me/movies/5/watched
    [HttpPost("watched")]
    public async Task<IActionResult> MarkWatched(int movieId)
    {
        if (!await MovieExists(movieId)) return NotFound(new { error = "Film bulunamadı." });
        await _watched.MarkAsync(UserId, movieId);
        return NoContent();
    }

    // DELETE api/me/movies/5/watched: yorum varken kaldırılamaz
    [HttpDelete("watched")]
    public async Task<IActionResult> UnmarkWatched(int movieId)
    {
        if (await HasReview(movieId))
            return Conflict(new { error = "Bu filme yorum yazdığın için izlendi kaldırılamaz. Önce yorumunu sil." });

        await _watched.UnmarkAsync(UserId, movieId);
        return NoContent();
    }

    // POST api/me/movies/5/favorite: en fazla 4 film
    [HttpPost("favorite")]
    public async Task<IActionResult> AddFavorite(int movieId) =>
        await _favorites.AddAsync(UserId, movieId) switch
        {
            FavoriteResult.Ok => NoContent(),
            FavoriteResult.MovieNotFound => NotFound(new { error = "Film bulunamadı." }),
            FavoriteResult.AlreadyExists => Conflict(new { error = "Bu film zaten favorilerinde." }),
            FavoriteResult.LimitReached => Conflict(new
            {
                error = $"En fazla {FavoriteService.MaxFavorites} favori film seçebilirsin. Önce birini çıkar."
            }),
            _ => StatusCode(500, new { error = "Beklenmeyen bir hata oluştu." })
        };

    // DELETE api/me/movies/5/favorite
    [HttpDelete("favorite")]
    public async Task<IActionResult> RemoveFavorite(int movieId) =>
        await _favorites.RemoveAsync(UserId, movieId) == FavoriteResult.Ok
            ? NoContent()
            : NotFound(new { error = "Bu film favorilerinde değil." });
}
