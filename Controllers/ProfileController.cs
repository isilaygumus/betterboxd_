using System.Security.Claims;
using betterboxd_web.Data;
using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Controllers;

// Giriş yapmış kullanıcının profili (mobil Profil ekranı)
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ApiUser")]
public class ProfileController : ControllerBase
{
    private const int RecentWatchedCount = 10;
    private const int RecentReviewCount = 5;

    private readonly BetterboxdContext _context;
    private readonly ListService _lists;
    private readonly FavoriteService _favorites;
    private readonly WatchedService _watched;

    public ProfileController(BetterboxdContext context, ListService lists,
        FavoriteService favorites, WatchedService watched)
    {
        _context = context;
        _lists = lists;
        _favorites = favorites;
        _watched = watched;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET api/profile
    [HttpGet]
    public async Task<ProfileDto> Get()
    {
        var userId = UserId;

        var favorites = await _favorites.GetAsync(userId);
        var watched = await _watched.GetAsync(userId);

        var comments = _context.Reviews
            .Where(r => r.UserId == userId && r.Comment != null && r.Comment.Trim() != "");

        var recentReviews = await comments
            .OrderByDescending(r => r.CreatedAt)
            .Take(RecentReviewCount)
            .Select(r => new ProfileReviewDto
            {
                MovieId = r.MovieId,
                Title = r.Movie.Title,
                Year = r.Movie.Year,
                PosterUrl = r.Movie.PosterUrl,
                Rating = r.Rating,
                Comment = r.Comment!,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return new ProfileDto
        {
            UserName = User.Identity?.Name ?? "",
            Email = User.FindFirstValue(ClaimTypes.Email),
            WatchedCount = watched.Count,
            CommentCount = await comments.CountAsync(),
            ListCount = await _context.Lists.CountAsync(l => l.UserId == userId),
            Favorites = favorites.Select(m => new ProfileMovieDto
            {
                MovieId = m.Id,
                Title = m.Title,
                Year = m.Year,
                PosterUrl = m.PosterUrl
            }).ToList(),
            RecentWatched = watched.Take(RecentWatchedCount).Select(w => new ProfileWatchedDto
            {
                MovieId = w.Movie.Id,
                Title = w.Movie.Title,
                Year = w.Movie.Year,
                PosterUrl = w.Movie.PosterUrl,
                Rating = w.Rating,
                WatchedAt = w.WatchedAt
            }).ToList(),
            RecentReviews = recentReviews
        };
    }
}
