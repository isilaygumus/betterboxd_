using betterboxd_web.Data;
using betterboxd_web.Dtos;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

public enum ListResult
{
    Ok,
    ListNotFound,    
    Forbidden,       
    MovieNotFound,   
    MovieNotInList,  
    AlreadyInList    
}

public class ListService
{
    private readonly BetterboxdContext _context;

    public ListService(BetterboxdContext context)
    {
        _context = context;
    }

    private async Task<(ListResult Result, MovieList? List)> FindOwnedAsync(string userId, int listId)
    {
        var list = await _context.Lists.FindAsync(listId);

        if (list is null) return (ListResult.ListNotFound, null);
        if (list.UserId != userId) return (ListResult.Forbidden, null);
        return (ListResult.Ok, list);
    }

    public async Task<List<ListSummaryDto>> GetMineAsync(string userId) =>
        await _context.Lists
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new ListSummaryDto
            {
                Id = l.Id,
                Name = l.Name,
                Description = l.Description,
                MovieCount = l.ListMovies.Count,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync();

    // Filmin bulunduğu, kullanıcıya ait listelerin id'leri
    public async Task<List<int>> GetListIdsWithMovieAsync(string userId, int movieId) =>
        await _context.ListMovies
            .Where(lm => lm.MovieId == movieId && lm.MovieList.UserId == userId)
            .Select(lm => lm.MovieListId)
            .ToListAsync();

    // Liste kartlarında gösterilecek ilk birkaç afiş (liste id -> afiş adresleri)
    public async Task<Dictionary<int, List<string>>> GetPreviewPostersAsync(string userId, int perList = 5)
    {
        var rows = await _context.ListMovies
            .Where(lm => lm.MovieList.UserId == userId && lm.Movie.PosterUrl != null)
            .OrderBy(lm => lm.AddedAt)
            .Select(lm => new { lm.MovieListId, lm.Movie.PosterUrl })
            .ToListAsync();

        return rows
            .GroupBy(r => r.MovieListId)
            .ToDictionary(g => g.Key, g => g.Take(perList).Select(r => r.PosterUrl!).ToList());
    }

    public async Task<(ListResult Result, ListDetailDto? List)> GetByIdAsync(string userId, int listId)
    {
        var (result, _) = await FindOwnedAsync(userId, listId);
        if (result != ListResult.Ok) return (result, null);

        var detail = await _context.Lists
            .Where(l => l.Id == listId)
            .Select(l => new ListDetailDto
            {
                Id = l.Id,
                Name = l.Name,
                Description = l.Description,
                CreatedAt = l.CreatedAt,
                Movies = l.ListMovies
                    .OrderByDescending(lm => lm.AddedAt)
                    .Select(lm => new ListMovieDto
                    {
                        MovieId = lm.MovieId,
                        Title = lm.Movie.Title,
                        Director = lm.Movie.Director,
                        Year = lm.Movie.Year,
                        Rating = lm.Movie.Rating,
                        PosterUrl = lm.Movie.PosterUrl,
                        AddedAt = lm.AddedAt
                    })
                    .ToList()
            })
            .FirstAsync();

        return (ListResult.Ok, detail);
    }

    public async Task<ListSummaryDto> CreateAsync(string userId, ListSaveDto dto)
    {
        var list = new MovieList
        {
            UserId = userId,
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim()
        };

        _context.Lists.Add(list);
        await _context.SaveChangesAsync();

        return new ListSummaryDto
        {
            Id = list.Id,
            Name = list.Name,
            Description = list.Description,
            MovieCount = 0,
            CreatedAt = list.CreatedAt
        };
    }

    public async Task<ListResult> UpdateAsync(string userId, int listId, ListSaveDto dto)
    {
        var (result, list) = await FindOwnedAsync(userId, listId);
        if (result != ListResult.Ok) return result;

        list!.Name = dto.Name.Trim();
        list.Description = dto.Description?.Trim();
        await _context.SaveChangesAsync();
        return ListResult.Ok;
    }

    public async Task<ListResult> DeleteAsync(string userId, int listId)
    {
        var (result, list) = await FindOwnedAsync(userId, listId);
        if (result != ListResult.Ok) return result;

        _context.Lists.Remove(list!);
        await _context.SaveChangesAsync();
        return ListResult.Ok;
    }

    public async Task<ListResult> AddMovieAsync(string userId, int listId, int movieId)
    {
        var (result, _) = await FindOwnedAsync(userId, listId);
        if (result != ListResult.Ok) return result;

        if (!await _context.Movies.AnyAsync(m => m.Id == movieId))
            return ListResult.MovieNotFound;

        if (await _context.ListMovies.AnyAsync(lm => lm.MovieListId == listId && lm.MovieId == movieId))
            return ListResult.AlreadyInList;

        _context.ListMovies.Add(new ListMovie { MovieListId = listId, MovieId = movieId });

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ListResult.AlreadyInList;
        }

        return ListResult.Ok;
    }

    public async Task<ListResult> RemoveMovieAsync(string userId, int listId, int movieId)
    {
        var (result, _) = await FindOwnedAsync(userId, listId);
        if (result != ListResult.Ok) return result;

        var item = await _context.ListMovies
            .FirstOrDefaultAsync(lm => lm.MovieListId == listId && lm.MovieId == movieId);

        if (item is null) return ListResult.MovieNotInList;

        _context.ListMovies.Remove(item);
        await _context.SaveChangesAsync();
        return ListResult.Ok;
    }
}