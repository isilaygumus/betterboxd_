namespace betterboxd_web.Services;

// 2026 Oscar (98. Akademi Ödülleri, 15 Mart 2026) En İyi Film adayları.
// Veritabanında Oscar bilgisi olmadığı için burada tutulur; filmler TMDB id ile eşleştirilir.
// Filmlerin kendisi CuratedSeed ile TMDB'den eklenir.
public static class OscarData
{
    public const string Title = "2026 Oscar En İyi Film adayları";
    public const string Description = "98. Akademi Ödülleri (15 Mart 2026).";

    public record Nominee(int TmdbId, string Title, bool Winner = false);

    public static readonly List<Nominee> BestPicture = new()
    {
        new(1054867, "One Battle After Another", Winner: true),
        new(701387, "Bugonia"),
        new(911430, "F1"),
        new(1062722, "Frankenstein"),
        new(858024, "Hamnet"),
        new(1317288, "Marty Supreme"),
        new(1220564, "The Secret Agent"),
        new(1124566, "Sentimental Value"),
        new(1233413, "Sinners"),
        new(1241983, "Train Dreams"),
    };

    public static Nominee? Find(int? tmdbId) =>
        tmdbId is null ? null : BestPicture.FirstOrDefault(n => n.TmdbId == tmdbId);
}
