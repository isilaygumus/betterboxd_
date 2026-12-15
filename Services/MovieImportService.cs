using betterboxd_web.Data;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace betterboxd_web.Services;

public enum TmdbAddResult
{
    Added,
    AlreadyExists,
    NotFound,
    MissingData
}
public class MovieImportService
{
    private readonly BetterboxdContext _context;
    private readonly TmdbService _tmdb;
    private readonly ILogger<MovieImportService> _logger;

    public MovieImportService(BetterboxdContext context, TmdbService tmdb, ILogger<MovieImportService> logger)
    {
        _context = context;
        _tmdb = tmdb;
        _logger = logger;
    }

    // TMDB'nin popüler filmlerinden pages * 20 tanesini veritabanına ekler.
    // Aynı TmdbId ile kayıtlı film tekrar eklenmez.
    // Tek bir filmdeki hata o filmi atlatır, aktarım durmaz.
    public async Task<(int Added, int Skipped)> ImportPopularAsync(int pages)
    {
        pages = Math.Clamp(pages, 1, 10);

        var tmdbGenres = (await _tmdb.GetGenresAsync()).ToDictionary(g => g.Id, g => g.Name);
        int added = 0, skipped = 0;

        for (int page = 1; page <= pages; page++)
        {
            List<TmdbMovie> movies;
            try
            {
                movies = await _tmdb.GetPopularAsync(page);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogWarning(ex, "TMDB sayfa {Page} alınamadı, aktarım durduruldu.", page);
                break;
            }

            foreach (var t in movies)
            {
                try
                {
                    if (await ImportOneAsync(t, tmdbGenres)) added++;
                    else skipped++;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "TMDB filmi atlandı: {TmdbId} {Title}", t.Id, t.Title);
                    // Hatalı kayıt takip listesinde kalmasın, sonraki kayıtları bozmasın
                    _context.ChangeTracker.Clear();
                    skipped++;
                }
            }
        }

        return (added, skipped);
    }
    public async Task<(TmdbAddResult Result, Movie? Movie)> AddByTmdbIdAsync(int tmdbId)
    {
        if (await _context.Movies.AnyAsync(m => m.TmdbId == tmdbId))
            return (TmdbAddResult.AlreadyExists, null);

        var t = await _tmdb.GetMovieAsync(tmdbId);

        if (t is null)
            return (TmdbAddResult.NotFound, null);

        var genreNames = t.Genres.ToDictionary(g => g.Id, g => g.Name);

        if (!await ImportOneAsync(t, genreNames))
            return (TmdbAddResult.MissingData, null);

        var movie = await _context.Movies.FirstAsync(m => m.TmdbId == tmdbId);
        return (TmdbAddResult.Added, movie);
    }

    private async Task<bool> ImportOneAsync(TmdbMovie t, Dictionary<int, string> tmdbGenres)
    {
        if (string.IsNullOrWhiteSpace(t.Title) || t.PosterPath is null ||
            t.ReleaseDate is null || t.ReleaseDate.Length < 4 ||
            !int.TryParse(t.ReleaseDate[..4], out var year))
            return false;

        if (await _context.Movies.AnyAsync(m => m.TmdbId == t.Id))
            return false;

        // TMDB'de bir filmin birden çok türü var, bizde tek tür: ilkini al
        var genreName = t.GenreIds
            .Select(id => tmdbGenres.GetValueOrDefault(id))
            .FirstOrDefault(n => n != null) ?? "Other";
        genreName = Trunc(genreName, 50);

        var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Ad == genreName);
        if (genre is null)
        {
            genre = new Genre { Ad = genreName };
            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();
        }

        // Yönetmen alınamazsa (hata ya da zaman aşımı) film yine de eklenir
        string? director = null;
        try
        {
            director = await _tmdb.GetDirectorAsync(t.Id);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
        }

        _context.Movies.Add(new Movie
        {
            TmdbId = t.Id,
            Title = Trunc(t.Title, 150),
            Director = Trunc(director ?? "Unknown", 100),
            Year = year,
            Rating = Math.Round((decimal)t.VoteAverage / 2m, 1), // TMDB 10 üzerinden, biz 5 üzerinden
            BaseRating = Math.Round((decimal)t.VoteAverage / 2m, 1),
            PosterUrl = $"https://image.tmdb.org/t/p/w342{t.PosterPath}",
            GenreId = genre.Id,
            AddedDate = DateTime.UtcNow,
            Description = string.IsNullOrWhiteSpace(t.Overview) ? null : Trunc(t.Overview, 2000)
        });

        await _context.SaveChangesAsync(); // her film ayrı kaydedilir
        return true;
    }

    private static string Trunc(string s, int max) => s.Length <= max ? s : s[..max];
}