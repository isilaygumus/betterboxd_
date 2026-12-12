using betterboxd_web.Data;
using betterboxd_web.Dtos;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

// Lists sayfasındaki hazır listeler. Veritabanına kaydedilmez, her istekte filmlerden oluşturulur;
// yeni film eklenince listeler kendiliğinden güncellenir.
public class CuratedListService
{
    // Bir tür / yönetmen / dönem listesi en az bu kadar filmle gösterilir
    private const int MinMovies = 2;

    private readonly BetterboxdContext _context;

    public CuratedListService(BetterboxdContext context) => _context = context;

    public async Task<List<CuratedListDto>> GetAllAsync()
    {
        var movies = await _context.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .ToListAsync();

        var lists = new List<CuratedListDto>();

        // Öne çıkanlar
        lists.Add(Oscar(movies));
        lists.Add(new CuratedListDto
        {
            Section = "Öne çıkanlar",
            Kind = "en-iyiler",
            Title = "En yüksek puanlı 10 film",
            Description = "Betterboxd'da en yüksek puana sahip filmler.",
            Movies = movies.OrderByDescending(m => m.Rating).ThenBy(m => m.Title).Take(10).Select(ToDto).ToList()
        });

        // Türler
        foreach (var g in movies.Where(m => m.Genre != null).GroupBy(m => m.GenreId).OrderBy(g => g.First().Genre!.Ad))
        {
            var genreName = g.First().Genre!.Ad;
            lists.Add(new CuratedListDto
            {
                Section = "Türler",
                Kind = "tur",
                Key = g.Key.ToString(),
                Title = genreName,
                Description = $"{genreName} türündeki filmler, puana göre.",
                Movies = g.OrderByDescending(m => m.Rating).Select(ToDto).ToList()
            });
        }

        // Yönetmenler
        foreach (var g in movies.Where(m => m.Director != "Bilinmiyor").GroupBy(m => m.Director).OrderBy(g => g.Key))
        {
            lists.Add(new CuratedListDto
            {
                Section = "Yönetmenler",
                Kind = "yonetmen",
                Key = g.Key,
                Title = $"{g.Key} filmleri",
                Description = $"{g.Key} imzalı filmler, yıla göre.",
                Movies = g.OrderBy(m => m.Year).Select(ToDto).ToList()
            });
        }

        // Dönemler (on yıllar)
        foreach (var g in movies.GroupBy(m => m.Year / 10 * 10).OrderByDescending(g => g.Key))
        {
            lists.Add(new CuratedListDto
            {
                Section = "Dönemler",
                Kind = "donem",
                Key = g.Key.ToString(),
                Title = DecadeName(g.Key),
                Description = $"{g.Key}–{g.Key + 9} yılları arasındaki filmler.",
                Movies = g.OrderBy(m => m.Year).ThenByDescending(m => m.Rating).Select(ToDto).ToList()
            });
        }

        // Oscar ve öne çıkanlar her zaman; diğerleri en az MinMovies filmle
        return lists
            .Where(l => l.Movies.Count > 0 && (l.Section == "Öne çıkanlar" || l.Movies.Count >= MinMovies))
            .ToList();
    }

    public async Task<CuratedListDto?> GetAsync(string kind, string? key) =>
        (await GetAllAsync()).FirstOrDefault(l =>
            l.Kind == kind && string.Equals(l.Key, key, StringComparison.OrdinalIgnoreCase));

    private static CuratedListDto Oscar(List<Movie> movies)
    {
        var nominees = movies
            .Select(m => (Movie: m, Nominee: OscarData.Find(m.Director, m.Year)))
            .Where(x => x.Nominee != null)
            .OrderByDescending(x => x.Movie.Year)
            .ThenByDescending(x => x.Nominee!.Winner)
            .Select(x =>
            {
                var dto = ToDto(x.Movie);
                dto.Group = $"{OscarData.CeremonyNumber(x.Movie.Year)}. Oscar · {x.Movie.Year} filmleri";
                dto.Winner = x.Nominee!.Winner;
                return dto;
            })
            .ToList();

        return new CuratedListDto
        {
            Section = "Öne çıkanlar",
            Kind = "oscar",
            Title = "Oscar En İyi Film adayları",
            Description = "Yıllara göre En İyi Film adayı olan filmler. 🏆 ödülü kazananları gösterir.",
            Movies = nominees
        };
    }

    // 1990 -> "1990'lar", 2020 -> "2020'ler" (Türkçe ünlü uyumu son iki haneye göre)
    private static string DecadeName(int decade)
    {
        var lar = (decade % 100) switch { 10 or 30 or 40 or 60 or 90 => "lar", _ => "ler" };
        return $"{decade}'{lar}";
    }

    private static CuratedMovieDto ToDto(Movie m) => new()
    {
        MovieId = m.Id,
        Title = m.Title,
        Director = m.Director,
        Year = m.Year,
        Rating = m.Rating,
        PosterUrl = m.PosterUrl
    };
}
