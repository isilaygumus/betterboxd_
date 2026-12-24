using System.Security.Claims;
using betterboxd_web.Data;
using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
    private readonly UserManager<IdentityUser> _userManager;
    private readonly AccountService _account;
    private readonly PhotoService _photos;

    public ProfileController(BetterboxdContext context, ListService lists,
        FavoriteService favorites, WatchedService watched,
        UserManager<IdentityUser> userManager, AccountService account, PhotoService photos)
    {
        _context = context;
        _lists = lists;
        _favorites = favorites;
        _watched = watched;
        _userManager = userManager;
        _account = account;
        _photos = photos;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET api/profile
    [HttpGet]
    public async Task<ProfileDto> Get()
    {
        var userId = UserId;
        // Ad ve e-posta token'dan değil veritabanından: profil düzenlenince hemen yeni hali görünsün
        var user = await _userManager.FindByIdAsync(userId);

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
            UserName = user?.UserName ?? User.Identity?.Name ?? "",
            Email = user?.Email ?? User.FindFirstValue(ClaimTypes.Email),
            PhotoUrl = await _photos.GetUrlAsync(userId),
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

    // PUT api/profile  { userName, email }  -> güncel { userName, email }
    [HttpPut]
    public async Task<IActionResult> Update(ProfileUpdateDto dto)
    {
        var user = await _userManager.FindByIdAsync(UserId);
        if (user is null) return Unauthorized();

        var result = await _account.UpdateAccountAsync(user, dto.UserName, dto.Email);
        if (!result.Succeeded) return BadRequest(Errors(result));

        return Ok(new { userName = user.UserName, email = user.Email });
    }

    // POST api/profile/password  { currentPassword, newPassword }
    [HttpPost("password")]
    public async Task<IActionResult> ChangePassword(PasswordChangeDto dto)
    {
        var user = await _userManager.FindByIdAsync(UserId);
        if (user is null) return Unauthorized();

        var result = await _account.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded) return BadRequest(Errors(result));

        return NoContent();
    }

    //POST api/profile/photo
    [HttpPost("photo")]
    public async Task<IActionResult> UploadPhoto(IFormFile? photo)
    {
        var error = await _photos.SaveAsync(UserId, photo);
        if (error is not null) return BadRequest(new { error });
        return Ok(new { photoUrl = await _photos.GetUrlAsync(UserId) });
    }

    //DELETE api/profile/photo
    [HttpDelete("photo")]
    public async Task<IActionResult> DeletePhoto()
    {
        await _photos.DeleteAsync(UserId);
        return NoContent();
    }

    // Mobilin okuduğu biçim: { "error": "..." } (birden çok hata alt alta)
    private static object Errors(IdentityResult r) =>
        new { error = string.Join("\n", r.Errors.Select(e => e.Description)) };
}
