using betterboxd_web.Data;
using betterboxd_web.Models;
using betterboxd_web.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace betterboxd_web.Pages.Movies;

public class DetailsModel : PageModel
{
    private readonly BetterboxdContext _context;

    public DetailsModel(BetterboxdContext context) => _context = context;

    public Movie Movie { get; set; } = null!;
    public List<Movie> RelatedMovies { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public Review? MyReview { get; set; }

    public string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ;
    public bool IsLoggedIn => User.Identity?.IsAuthenticated ?? false;
    [TempData]
    public string? Message { get; set; }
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
        if (userId is null) return Challenge();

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
        if (userId is null) return Challenge();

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
        MyReview = userId is null ? null : Reviews.FirstOrDefault(r => r.UserId == userId);

        return true;
    }
}