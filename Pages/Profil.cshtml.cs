using System.Security.Claims;
using betterboxd_web.Data;
using betterboxd_web.Dtos;
using betterboxd_web.Models;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages
{
    // Giriş yapmış kullanıcının profili: bilgileri, yorumları, izleme listesi ve listeleri
    public class ProfilModel : PageModel
    {
        private const int RecentReviewCount = 5;
        private const int RecentWatchedCount = 6;

        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly BetterboxdContext _context;
        private readonly ListService _lists;
        private readonly WatchlistService _watchlist;
        private readonly FavoriteService _favorites;
        private readonly WatchedService _watched;
        private readonly PhotoService _photos;

        public ProfilModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager,
            BetterboxdContext context, ListService lists, WatchlistService watchlist, FavoriteService favorites,
            WatchedService watched, PhotoService photos)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
            _lists = lists;
            _watchlist = watchlist;
            _favorites = favorites;
            _watched = watched;
            _photos = photos;
        }

        // Favori filmler: en fazla 4, profilin en üstünde tek satır
        public List<Movie> Favorites { get; set; } = new();

        public string Username { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhotoUrl { get; set; }

        // Son izlenenler: "İzlendi" ile işaretlenen ya da yorum yazılan filmler, en son izlenen başta
        public int WatchedCount { get; set; }
        public List<WatchedEntry> RecentWatched { get; set; } = new();

        // Son yorumlar: sadece yazılı yorumu olanlar
        public int CommentCount { get; set; }
        public List<Review> RecentReviews { get; set; } = new();

        // Kullanıcının kendi listeleri ve izleme listesi sadece profilde görünür
        public List<ListSummaryDto> MyLists { get; set; } = new();
        public Dictionary<int, List<string>> ListPosters { get; set; } = new();
        public List<WatchlistItemDtos> Watchlist { get; set; } = new();

        // Liste silinince detay sayfasından gelen bildirim
        [TempData]
        public string? Message { get; set; }

        // Profil düzenleme sayfasından dönüş mesajı (sayfanın en üstünde)
        [TempData]
        public string? HesapMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return RedirectToPage("/Account/Login");

            Username = user.UserName ?? string.Empty;
            Email = user.Email;
            PhotoUrl = await _photos.GetUrlAsync(user.Id);

            var reviews = _context.Reviews.Where(r => r.UserId == user.Id);
            Favorites = await _favorites.GetAsync(user.Id);

            var watched = await _watched.GetAsync(user.Id);
            WatchedCount = watched.Count;
            RecentWatched = watched.Take(RecentWatchedCount).ToList();

            var comments = reviews.Where(r => r.Comment != null && r.Comment.Trim() != "");
            CommentCount = await comments.CountAsync();
            RecentReviews = await comments
                .Include(r => r.Movie)
                .OrderByDescending(r => r.CreatedAt)
                .Take(RecentReviewCount)
                .AsNoTracking()
                .ToListAsync();

            MyLists = await _lists.GetMineAsync(user.Id);
            ListPosters = await _lists.GetPreviewPostersAsync(user.Id);
            Watchlist = await _watchlist.GetAsync(user.Id);

            return Page();
        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            await _signInManager.SignOutAsync();
            return RedirectToPage("/Index");
        }
    }
}
