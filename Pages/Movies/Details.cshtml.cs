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
    private readonly FavoriteService _favorites;
    private readonly WatchedService _watched;
    private readonly ReviewService _reviewService;

    public DetailsModel(BetterboxdContext context, WatchlistService watchlist, ListService lists,
     FavoriteService favorites, WatchedService watched, ReviewService reviewService)
    {
        _context = context;
        _watchlist = watchlist;
        _lists = lists;
        _favorites = favorites;
        _watched = watched;
        _reviewService = reviewService;
    }

    public Movie Movie { get; set; } = null!;
    public List<Movie> RelatedMovies { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    // Kendi yorumlarımdan biri; puanım hepsinde aynı. Hiç yorum/puan yoksa null.
    public Review? MyReview { get; set; }
    // Filme puan veren kullanıcı sayısı (birden çok yorum yazan bir kez sayılır)
    public int RatingCount { get; set; }

    public bool InWatchlist { get; set; }
    public List<ListSummaryDto> MyLists { get; set; } = new ();

    // Favoriler: en fazla FavoriteService.MaxFavorites film
    public bool IsFavorite { get; set; }
    public bool FavoritesFull { get; set; }

    // İzlendi: kullanıcı işaretlediyse ya da yorum yazdıysa. Puan/yorum formu sadece izlenmiş filmde görünür.
    public bool IsWatched { get; set; }

    // Bu filmin bulunduğu kendi listelerim (Listeye ekle kartında işaretli gelir)
    public HashSet<int> ListIdsWithMovie { get; set; } = new();

    // Puan/yorum kaydı hatalı dönerse İzlendi kartı açık gösterilir
    public bool WatchedCardOpen { get; set; }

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
        // İsteğe bağlı: puansız kayıt filmi sadece "izlendi" yapar. Yorum için puan gerekir.
        [Range(1, 10, ErrorMessage = "Puan 0,5 ile 5 arasında olmalı.")]
        public int? RatingHalves { get; set; }

        [StringLength(1000, ErrorMessage = "Yorum en fazla 1000 karakter olabilir.")]
        public string? Comment { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await LoadAsync(id)) return NotFound();
        // Kartta kullanıcının şimdiki puanı seçili gelsin
         if (MyReview is not null) Input.RatingHalves = (int)(MyReview.Rating * 2);

        return Page();
    }

    public async Task<IActionResult> OnPostAddReviewAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        if (!await _context.Movies.AnyAsync(m => m.Id == id)) return NotFound();

        var comment = string.IsNullOrWhiteSpace(Input.Comment) ? null : Input.Comment.Trim();
        // Daha önce puan verildiyse ve yeni puan seçilmediyse eski puan geçerli kalır
        var oldRating = await _context.Reviews
                    .Where(r => r.MovieId == id && r.UserId == userId)
                    .Select(r => (decimal?)r.Rating)
                    .FirstOrDefaultAsync();
        var rating = Input.RatingHalves / 2m ?? oldRating;

        // Yorumlar puanla kaydedilir (mobil uygulama ve API puanı zorunlu bekliyor)
        if (comment is not null && rating is null)
            ModelState.AddModelError("Input.RatingHalves", "Yorum yazmak için bir puan da seç.");

        if (!ModelState.IsValid)
        {
            WatchedCardOpen = true; // hatayı göstermek için İzlendi kartı açık gelsin
            await LoadAsync(id);
            return Page();
        }

        // Puan ya da yorum verilsin verilmesin film izlendi sayılır
        await _watched.MarkAsync(userId, id);

        if (rating is null)
        {
            Message = "Film izlendi olarak kaydedildi.";
            return RedirectToPage(new { id });
        }

        await _reviewService.AddAsync(userId, id, rating.Value, comment);

        Message = comment is null ? "Puanın kaydedildi." : "Yorumun eklendi.";
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUnmarkWatchedAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        // Yorumu olan film izlenmiş sayılmaya devam eder
        if (await _context.Reviews.AnyAsync(r => r.MovieId == id && r.UserId == userId))
        {
            ErrorMessage = "Bu filme yorum yazdığın için izlendi kaldırılamaz. Önce yorumunu sil.";
            return RedirectToPage(new { id });
        }

        await _watched.UnmarkAsync(userId, id);
        Message = "İzlendi işareti kaldırıldı.";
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

    public async Task<IActionResult> OnPostAddToFavoritesAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        switch (await _favorites.AddAsync(userId, id))
        {
            case FavoriteResult.MovieNotFound:
                return NotFound();
            case FavoriteResult.AlreadyExists:
                ErrorMessage = "Bu film zaten favorilerinde.";
                break;
            case FavoriteResult.LimitReached:
                ErrorMessage = $"En fazla {FavoriteService.MaxFavorites} favori film seçebilirsin. Önce birini çıkar.";
                break;
            default:
                Message = "Film favorilerine eklendi.";
                break;
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRemoveFromFavoritesAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        if (await _favorites.RemoveAsync(userId, id) == FavoriteResult.Ok)
            Message = "Film favorilerinden çıkarıldı.";
        else
            ErrorMessage = "Bu film favorilerinde değil.";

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

    // Listeye ekle kartı: işaretli listelere ekler, işareti kaldırılanlardan çıkarır,
    // yeni liste adı yazıldıysa listeyi oluşturup filmi ona da ekler
    public async Task<IActionResult> OnPostSaveListsAsync(int id, int[] listIds, string? newListName)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToLogin();

        if (!await _context.Movies.AnyAsync(m => m.Id == id)) return NotFound();

        var myLists = await _lists.GetMineAsync(userId);
        var current = (await _lists.GetListIdsWithMovieAsync(userId, id)).ToHashSet();
        var selected = listIds.Where(l => myLists.Any(m => m.Id == l)).ToHashSet();

        var added = new List<string>();
        var removed = new List<string>();

        foreach (var l in myLists)
        {
            if (selected.Contains(l.Id) && !current.Contains(l.Id)
                && await _lists.AddMovieAsync(userId, l.Id, id) == ListResult.Ok)
                added.Add(l.Name);
            else if (!selected.Contains(l.Id) && current.Contains(l.Id)
                && await _lists.RemoveMovieAsync(userId, l.Id, id) == ListResult.Ok)
                removed.Add(l.Name);
        }

        var name = newListName?.Trim();
        if (!string.IsNullOrEmpty(name))
        {
            if (name.Length > 100)
            {
                ErrorMessage = "Liste adı en fazla 100 karakter olabilir.";
            }
            else
            {
                var created = await _lists.CreateAsync(userId, new ListSaveDto { Name = name });
                await _lists.AddMovieAsync(userId, created.Id, id);
                added.Add(created.Name);
            }
        }

        var parts = new List<string>();
        if (added.Any()) parts.Add($"Eklendi: {string.Join(", ", added)}");
        if (removed.Any()) parts.Add($"Çıkarıldı: {string.Join(", ", removed)}");
        if (parts.Any()) Message = string.Join(" · ", parts);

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
        RatingCount = Reviews.Select(r => r.UserId).Distinct().Count();


        var userId = CurrentUserId;
        if (userId is not null)
        {
            MyReview = Reviews.FirstOrDefault(r => r.UserId == userId);
            InWatchlist = await _watchlist.ContainsAsync(userId, id);
            MyLists = await _lists.GetMineAsync(userId);
            ListIdsWithMovie = (await _lists.GetListIdsWithMovieAsync(userId, id)).ToHashSet();
            IsFavorite = await _favorites.ContainsAsync(userId, id);
            IsWatched = MyReview is not null || await _watched.IsMarkedAsync(userId, id);
            FavoritesFull = !IsFavorite && await _favorites.CountAsync(userId) >= FavoriteService.MaxFavorites;
        }

        return true;
    }
}
