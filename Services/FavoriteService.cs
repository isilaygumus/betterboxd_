using betterboxd_web.Data;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

public enum FavoriteResult
{
    Ok,
    MovieNotFound,
    AlreadyExists,
    LimitReached,
    NotInFavorites
}

// Favori filmler: Letterboxd'daki gibi kullanıcı başına en fazla 4 film
public class FavoriteService
{
    public const int MaxFavorites = 4;

    private readonly BetterboxdContext _context;

    public FavoriteService(BetterboxdContext context) => _context = context;

    // Eklenme sırasına göre (ilk eklenen en solda)
    public async Task<List<Movie>> GetAsync(string userId) =>
        await _context.FavoriteMovies
            .Where(f => f.UserId == userId)
            .OrderBy(f => f.AddedAt)
            .Select(f => f.Movie)
            .AsNoTracking()
            .ToListAsync();

    public async Task<bool> ContainsAsync(string userId, int movieId) =>
        await _context.FavoriteMovies.AnyAsync(f => f.UserId == userId && f.MovieId == movieId);

    public async Task<int> CountAsync(string userId) =>
        await _context.FavoriteMovies.CountAsync(f => f.UserId == userId);

    public async Task<FavoriteResult> AddAsync(string userId, int movieId)
    {
        if (!await _context.Movies.AnyAsync(m => m.Id == movieId))
            return FavoriteResult.MovieNotFound;

        if (await ContainsAsync(userId, movieId))
            return FavoriteResult.AlreadyExists;

        if (await CountAsync(userId) >= MaxFavorites)
            return FavoriteResult.LimitReached;

        _context.FavoriteMovies.Add(new FavoriteMovie { UserId = userId, MovieId = movieId });

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return FavoriteResult.AlreadyExists;
        }

        return FavoriteResult.Ok;
    }

    public async Task<FavoriteResult> RemoveAsync(string userId, int movieId)
    {
        var item = await _context.FavoriteMovies
            .FirstOrDefaultAsync(f => f.UserId == userId && f.MovieId == movieId);

        if (item is null) return FavoriteResult.NotInFavorites;

        _context.FavoriteMovies.Remove(item);
        await _context.SaveChangesAsync();
        return FavoriteResult.Ok;
    }
}
