using betterboxd_web.Data;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

// Profildeki "Son izlenenler" için bir kayıt: film, kullanıcının puanı (varsa) ve izlenme tarihi
public record WatchedEntry(Movie Movie, decimal? Rating, DateTime WatchedAt);

// İzlenen filmler: "İzlendi" ile işaretlenenler + yorum yazılanlar (mobilden yazılan yorumlar dahil)
public class WatchedService
{
    private readonly BetterboxdContext _context;

    public WatchedService(BetterboxdContext context) => _context = context;

    public async Task<bool> IsMarkedAsync(string userId, int movieId) =>
        await _context.WatchedMovies.AnyAsync(w => w.UserId == userId && w.MovieId == movieId);

    // İzlendi kaydı ekler; zaten varsa bir şey yapmaz
    public async Task MarkAsync(string userId, int movieId)
    {
        if (await IsMarkedAsync(userId, movieId)) return;

        _context.WatchedMovies.Add(new WatchedMovie { UserId = userId, MovieId = movieId });
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Aynı anda iki istek: kayıt zaten eklenmiş
            _context.ChangeTracker.Clear();
        }
    }

    public async Task<bool> UnmarkAsync(string userId, int movieId)
    {
        var item = await _context.WatchedMovies
            .FirstOrDefaultAsync(w => w.UserId == userId && w.MovieId == movieId);
        if (item is null) return false;

        _context.WatchedMovies.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    // Tüm izlenenler, en son izlenen başta
    public async Task<List<WatchedEntry>> GetAsync(string userId)
    {
        var marked = await _context.WatchedMovies
            .Where(w => w.UserId == userId)
            .Select(w => new { w.MovieId, Date = w.WatchedAt })
            .ToListAsync();

        var reviewed = await _context.Reviews
            .Where(r => r.UserId == userId)
            .Select(r => new { r.MovieId, Date = r.CreatedAt, r.Rating })
            .ToListAsync();

        // Bir filme birden fazla yorum olabilir; kullanıcının puanı hepsinde aynıdır
        var ratings = reviewed
                    .GroupBy(r => r.MovieId)
                    .ToDictionary(g => g.Key, g => g.First().Rating);
        var dates = marked.Select(m => (m.MovieId, m.Date))
            .Concat(reviewed.Select(r => (r.MovieId, r.Date)))
            .GroupBy(x => x.MovieId)
            .ToDictionary(g => g.Key, g => g.Max(x => x.Date));

        var ids = dates.Keys.ToList();
        var movies = await _context.Movies
            .Where(m => ids.Contains(m.Id))
            .AsNoTracking()
            .ToListAsync();

        return movies
            .Select(m => new WatchedEntry(m, ratings.TryGetValue(m.Id, out var r) ? r : null, dates[m.Id]))
            .OrderByDescending(e => e.WatchedAt)
            .ToList();
    }
}
