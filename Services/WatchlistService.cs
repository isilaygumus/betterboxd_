using betterboxd_web.Data;
using betterboxd_web.Dtos;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

public enum WatchlistResult
{
    Ok,
    MovieNotFound,
    NotInWatchlist,
    AlreadyExists
}

public class WatchlistService
{
    private readonly BetterboxdContext _context;

    public WatchlistService(BetterboxdContext context)
    {
        _context = context;
    }

    public async Task<List<WatchlistItemDtos>> GetAsync(string userId) =>
        await _context.WatchlistItems
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .Select(w => new WatchlistItemDtos
            {
                MovieId = w.MovieId,
                Title = w.Movie.Title,
                Year = w.Movie.Year,
                Rating = w.Movie.Rating,
                PosterUrl = w.Movie.PosterUrl,
                AddedAt = w.AddedAt

            })
            .ToListAsync();

    public Task<bool> ContainsAsync(string userId, int movieId) =>
        _context.WatchlistItems.AnyAsync(w => w.UserId == userId && w.MovieId == movieId);

    public async Task<WatchlistResult> AddAsync(string userId, int movieId)
    {
        if (!await _context.Movies.AnyAsync(m => m.Id == movieId))
            return WatchlistResult.MovieNotFound;
        if (await ContainsAsync(userId, movieId))
            return WatchlistResult.AlreadyExists;

        _context.WatchlistItems.Add(new WatchlistItem { UserId = userId, MovieId = movieId });

        try
        {
            await _context.SaveChangesAsync();
        }
        catch(DbUpdateException)
        {
            return WatchlistResult.AlreadyExists;
        }

        return WatchlistResult.Ok;
    }

    public async Task<WatchlistResult> RemoveAsync(string userId, int movieId)
    {
        var item = await _context.WatchlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.MovieId == movieId);

        if (item is null)
            return WatchlistResult.NotInWatchlist;

        _context.WatchlistItems.Remove(item);
        await _context.SaveChangesAsync();
        return WatchlistResult.Ok;
    }
 }