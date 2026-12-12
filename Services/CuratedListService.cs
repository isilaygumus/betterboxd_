using betterboxd_web.Data;
using betterboxd_web.Dtos;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

// Lists sayfasındaki hazır listeler. Veritabanına kaydedilmez, her istekte filmlerden oluşturulur;
// yeni film eklenince listeler kendiliğinden güncellenir.
public class CuratedListService
{
    // Tür / yönetmen / dönem listeleri en az MinMovies filmle gösterilir, en fazla MaxMovies film içerir
    private const int MinMovies = 10;
    private const int MaxMovies = 20;

    // TMDB tür adları İngilizce geliyor; sayfada Türkçe gösterilir
    private static readonly Dictionary<string, string> GenreTr = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Action"] = "Aksiyon", ["Adventure"] = "Macera", ["Animation"] = "Animasyon",
        ["Comedy"] = "Komedi", ["Crime"] = "Suç", ["Documentary"] = "Belgesel",
        ["Drama"] = "Dram", ["Family"] = "Aile", ["Fantasy"] = "Fantastik",
        ["History"] = "Tarih", ["Horror"] = "Korku", ["Music"] = "Müzik",
        ["Mystery"] = "Gizem", ["Romance"] = "Romantik", ["Science Fiction"] = "Bilim Kurgu",
        ["TV Movie"] = "TV Filmi", ["Thriller"] = "Gerilim", ["War"] = "Savaş", ["Western"] = "Western"
    };

    private static readonly string[] UnknownDirectors = { "Unknown", "Bilinmiyor", "" };

    private readonly BetterboxdContext _context;

    public CuratedListService(BetterboxdContext context) => _context = context;

    public async Task<List<CuratedListDto>> GetAllAsync()
    {
        var movies = await _context.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .ToListAsync();

        var lists = new List<CuratedListDto>();

        // Öne çıkanlar: her zaman gösterilir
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
        foreach (var g in movies.Where(m => m.Genre != null && m.Genre.Ad != "Other").GroupBy(m => m.GenreId))
        {
            var name = GenreName(g.First().Genre!.Ad);
            lists.Add(Capped("Türler", "tur", g.Key.ToString(), name,
                $"{name} türünde en yüksek puanlı filmler.", g, byYear: false));
        }

        // Yönetmenler
        foreach (var g in movies.Where(m => !UnknownDirectors.Contains(m.Director.Trim())).GroupBy(m => m.Director.Trim()))
        {
            lists.Add(Capped("Yönetmenler", "yonetmen", g.Key, $"{g.Key} filmleri",
                $"{g.Key} imzalı filmler, yıla göre.", g, byYear: true));
        }

        // Dönemler (on yıllar)
        foreach (var g in movies.GroupBy(m => m.Year / 10 * 10))
        {
            lists.Add(Capped("Dönemler", "donem", g.Key.ToString(), DecadeName(g.Key),
                $"{g.Key}–{g.Key + 9} yıllarının en yüksek puanlı filmleri.", g, byYear: false));
        }

        // Bölüm içinde sıralama: türler ve yönetmenler ada göre, dönemler yeniden eskiye
        return lists
            .Where(l => l.Section == "Öne çıkanlar" ? l.Movies.Count > 0 : l.Movies.Count >= MinMovies)
            .OrderBy(l => SectionOrder(l.Section))
            .ThenBy(l => l.Kind == "donem" ? -int.Parse(l.Key!) : 0)
            .ThenBy(l => l.Section == "Öne çıkanlar" ? "" : l.Title)
            .ToList();
    }

    public async Task<CuratedListDto?> GetAsync(string kind, string? key) =>
        (await GetAllAsync()).FirstOrDefault(l =>
            l.Kind == kind && string.Equals(l.Key, key, StringComparison.OrdinalIgnoreCase));

    // En yüksek puanlı MaxMovies film; yönetmen listeleri yıla göre sıralı gösterilir
    private static CuratedListDto Capped(string section, string kind, string key, string title,
        string description, IEnumerable<Movie> movies, bool byYear)
    {
        var top = movies.OrderByDescending(m => m.Rating).ThenBy(m => m.Title).Take(MaxMovies);
        if (byYear) top = top.OrderBy(m => m.Year);

        return new CuratedListDto
        {
            Section = section,
            Kind = kind,
            Key = key,
            Title = title,
            Description = description,
            Movies = top.Select(ToDto).ToList()
        };
    }

    private static CuratedListDto Oscar(List<Movie> movies) => new()
    {
        Section = "Öne çıkanlar",
        Kind = "oscar",
        Title = OscarData.Title,
        Description = OscarData.Description,
        Movies = movies
            .Select(m => (Movie: m, Nominee: OscarData.Find(m.TmdbId)))
            .Where(x => x.Nominee != null)
            .OrderByDescending(x => x.Nominee!.Winner)
            .ThenBy(x => x.Movie.Title)
            .Select(x =>
            {
                var dto = ToDto(x.Movie);
                dto.Winner = x.Nominee!.Winner;
                return dto;
            })
            .ToList()
    };

    private static int SectionOrder(string section) => section switch
    {
        "Öne çıkanlar" => 0,
        "Türler" => 1,
        "Yönetmenler" => 2,
        _ => 3
    };

    private static string GenreName(string ad) => GenreTr.TryGetValue(ad, out var tr) ? tr : ad;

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
