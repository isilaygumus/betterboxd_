using betterboxd_web.Data;
using betterboxd_web.Models;
using betterboxd_web.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using betterboxd_web.Dtos;
using betterboxd_web.Services;

namespace betterboxd_web.Pages.Movies;

public class DetailsModel : PageModel
{
    private readonly BetterboxdContext _context;
    private readonly WatchlistService _watchlist;
    private readonly ListService _lists;

    public DetailsModel(BetterboxdContext context, WatchlistService watchlist, ListService lists)
    {
        _context = context;
        _watchlist = watchlist;
        _lists = lists;
    }

    public Movie Movie { get; set; } = null!;
    public List<Movie> RelatedMovies { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public Review? MyReview { get; set; }

    public bool InWatchlist { get; set; }
    public List<ListSummaryDto> MyLists { get; set; } = new ();

    public string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ;
    public bool IsLoggedIn => User.Identity?.IsAuthenticated ?? false;
    [TempData]
    public string? Message { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    [BindProperty]
    public ReviewInput Input { get; set; } = new();
    public class ReviewInput
    {
        // Puan yarım adımlarla seçilir (1 = 0,5 ... 10 = 5).
        // Ondalık sayı yerine tam sayı kullanıyoruz: Türkçe kültürde "4.5" yanlış okunabilir.
        [Required(ErrorMessage = "Lütfen bir puan seçin.")]
        [Range(1, 10, ErrorMessage = "Puan 0,5 ile 5 arasında olmalı.")]
        public int? RatingHalves { get; set; }

        [StringLength(1000, ErrorMessage = "Yorum en fazla 1000 karakter olabilir.")]
        public string? Comment { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await LoadAsync(id)) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAddReviewAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        if (!await _context.Movies.AnyAsync(m => m.Id == id)) return NotFound();

        if (await _context.Reviews.AnyAsync(r => r.MovieId == id && r.UserId == userId))
            ModelState.AddModelError(string.Empty,
                "Bu film için zaten yorum yazdınız. Yenisini yazmak için önce mevcut yorumunuzu silin.");

        if (!ModelState.IsValid)
        {
            await LoadAsync(id);
            return Page();
        }

        _context.Reviews.Add(new Review
        {
            MovieId = id,
            UserId = userId,
            Rating = Input.RatingHalves!.Value / 2m,
            Comment = string.IsNullOrWhiteSpace(Input.Comment) ? null : Input.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        await RatingHelper.UpdateMovieRatingAsync(_context, id);

        Message = "Yorumun eklendi.";
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteReviewAsync(int id, int reviewId)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.MovieId == id);

        if (review is null) return NotFound();
        if (review.UserId != userId) return Forbid(); // başkasının yorumunu silemez

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        await RatingHelper.UpdateMovieRatingAsync(_context, id);

        Message = "Yorumun silindi.";
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostAddToWatchlistAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        var result = await _watchlist.AddAsync(userId, id);

        switch (result)
        {
            case WatchlistResult.MovieNotFound:
                return NotFound();
            case WatchlistResult.AlreadyExists:
                ErrorMessage = "Bu film zaten izleme listende.";
                break;
            default:
                Message = "Film izleme listene eklendi.";
                break;
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRemoveFromWatchlistAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        var result = await _watchlist.RemoveAsync(userId, id);

        if (result == WatchlistResult.Ok)
            Message = "Film izleme listenden çıkarıldı.";
        else
            ErrorMessage = "Bu film izleme listende değil.";

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostAddToListAsync(int id, int listId)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        if (listId <= 0)
        {
            ErrorMessage = "Lütfen bir liste seçin.";
            return RedirectToPage(new { id });
        }

        var result = await _lists.AddMovieAsync(userId, listId, id);

        switch (result)
        {
            case ListResult.ListNotFound:
            case ListResult.MovieNotFound:
                return NotFound();

            case ListResult.Forbidden:
                // Başkasının listesine film eklenemez
                return StatusCode(StatusCodes.Status403Forbidden);

            case ListResult.AlreadyInList:
                ErrorMessage = $"Bu film \"{await ListNameAsync(userId, listId)}\" listesinde zaten var.";
                break;

            default:
                Message = $"Film \"{await ListNameAsync(userId, listId)}\" listesine eklendi.";
                break;
        }

        return RedirectToPage(new { id });
    }

    private IActionResult RedirectToLogin() => RedirectToPage("/Account/Login");

    private async Task<string> ListNameAsync(string userId, int listId) =>
        (await _lists.GetMineAsync(userId)).FirstOrDefault(l => l.Id == listId)?.Name ?? "liste";

    private async Task<bool> LoadAsync(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie is null) return false;

        Movie = movie;

        RelatedMovies = await _context.Movies
            .Where(m => m.GenreId == movie.GenreId && m.Id != movie.Id)
            .OrderByDescending(m => m.Rating)
            .Take(6)
            .ToListAsync();

        Reviews = await _context.Reviews
            .Where(r => r.MovieId == id)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var userId = CurrentUserId;
        if (userId is not null)
        {
            MyReview = Reviews.FirstOrDefault(r => r.UserId == userId);
            InWatchlist = await _watchlist.ContainsAsync(userId, id);
            MyLists = await _lists.GetMineAsync(userId);
        }

        return true;
    }
}
