using betterboxd_web.Data;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

// Lists sayfasındaki hazır listeler için TMDB'den çekilen filmler.
// Uygulama açılırken veritabanında olmayanlar MovieImportService ile eklenir,
// böylece ekipteki herkesin veritabanında aynı filmler olur.
// Film eklemek için TMDB id'sini listeye yazmak yeterli (themoviedb.org/movie/<id>).
public static class CuratedSeed
{
    public static readonly int[] TmdbIds =
    {
        // 2026 Oscar En İyi Film adayları
        701387, // Bugonia (2025)
        911430, // F1 (2025)
        1062722, // Frankenstein (2025)
        858024, // Hamnet (2025)
        1317288, // Marty Supreme (2025)
        1054867, // One Battle After Another (2025)
        1124566, // Sentimental Value (2025)
        1233413, // Sinners (2025)
        1220564, // The Secret Agent (2025)
        1241983, // Train Dreams (2025)

        // Christopher Nolan
        11660, // Following (1999)
        77, // Memento (2000)
        320, // Insomnia (2002)
        272, // Batman Begins (2005)
        1124, // The Prestige (2006)
        155, // The Dark Knight (2008)
        27205, // Inception (2010)
        49026, // The Dark Knight Rises (2012)
        157336, // Interstellar (2014)
        374720, // Dunkirk (2017)
        577922, // Tenet (2020)
        872585, // Oppenheimer (2023)

        // Wes Anderson
        13685, // Bottle Rocket (1996)
        11545, // Rushmore (1998)
        9428, // The Royal Tenenbaums (2001)
        421, // The Life Aquatic with Steve Zissou (2004)
        4538, // The Darjeeling Limited (2007)
        10315, // Fantastic Mr. Fox (2009)
        83666, // Moonrise Kingdom (2012)
        120467, // The Grand Budapest Hotel (2014)
        399174, // Isle of Dogs (2018)
        542178, // The French Dispatch of the Liberty, Kansas Evening Sun (2021)
        747188, // Asteroid City (2023)

        // Hayao Miyazaki
        15371, // The Castle of Cagliostro (1979)
        81, // Warriors of the Wind (1984)
        10515, // Castle in the Sky (1986)
        8392, // My Neighbor Totoro (1988)
        16859, // Kiki's Delivery Service (1989)
        11621, // Porco Rosso (1992)
        128, // Princess Mononoke (1997)
        129, // Spirited Away (2001)
        4935, // Howl's Moving Castle (2004)
        12429, // Ponyo (2008)
        149870, // The Wind Rises (2013)
        508883, // The Boy and the Heron (2023)

        // Quentin Tarantino
        500, // Reservoir Dogs (1992)
        680, // Pulp Fiction (1994)
        184, // Jackie Brown (1997)
        24, // Kill Bill: Vol. 1 (2003)
        393, // Kill Bill: Vol. 2 (2004)
        1991, // Death Proof (2007)
        16869, // Inglourious Basterds (2009)
        68718, // Django Unchained (2012)
        273248, // The Hateful Eight (2015)
        466272, // Once Upon a Time in... Hollywood (2019)

        // Denis Villeneuve
        35650, // Maelström (2000)
        22302, // Polytechnique (2009)
        46738, // Incendies (2010)
        181886, // Enemy (2014)

        // 1970'ler
        238, // The Godfather (1972)
        9552, // The Exorcist (1973)
        240, // The Godfather Part II (1974)
        578, // Jaws (1975)
        510, // One Flew Over the Cuckoo's Nest (1975)
        1366, // Rocky (1976)
        103, // Taxi Driver (1976)
        703, // Annie Hall (1977)
        11, // Star Wars (1977)
        948, // Halloween (1978)
        348, // Alien (1979)
        28, // Apocalypse Now (1979)

        // 1980'ler
        694, // The Shining (1980)
        85, // Raiders of the Lost Ark (1981)
        78, // Blade Runner (1982)
        601, // E.T. the Extra-Terrestrial (1982)
        1091, // The Thing (1982)
        105, // Back to the Future (1985)
        679, // Aliens (1986)
        562, // Die Hard (1988)
        639, // When Harry Met Sally... (1989)

        // 1990'lar
        769, // GoodFellas (1990)
        274, // The Silence of the Lambs (1991)
        137, // Groundhog Day (1993)
        424, // Schindler's List (1993)
        13, // Forrest Gump (1994)
        278, // The Shawshank Redemption (1994)
        76, // Before Sunrise (1995)
        807, // Se7en (1995)
        275, // Fargo (1996)
        115, // The Big Lebowski (1998)
        550, // Fight Club (1999)
        603, // The Matrix (1999)

        // Korku
        138843, // The Conjuring (2013)
        242224, // The Babadook (2014)
        270303, // It Follows (2015)
        310131, // The Witch (2016)
        419430, // Get Out (2017)
        447332, // A Quiet Place (2018)
        493922, // Hereditary (2018)
        530385, // Midsommar (2019)
        762504, // Nope (2022)
        1008042, // Talk to Me (2023)

        // Romantik
        804, // Roman Holiday (1953)
        114, // Pretty Woman (1990)
        597, // Titanic (1997)
        509, // Notting Hill (1999)
        843, // In the Mood for Love (2000)
        194, // Amélie (2001)
        80, // Before Sunset (2004)
        38, // Eternal Sunshine of the Spotless Mind (2004)
        11036, // The Notebook (2004)
        4348, // Pride & Prejudice (2005)
        19913, // (500) Days of Summer (2009)
        132344, // Before Midnight (2013)
        152601, // Her (2013)
        222935, // The Fault in Our Stars (2014)
        258480, // Carol (2015)
        313369, // La La Land (2016)
        398818, // Call Me by Your Name (2017)
        455207, // Crazy Rich Asians (2018)
        531428, // Portrait of a Lady on Fire (2019)
        666277, // Past Lives (2023)

        // Komedi
        747, // Shaun of the Dead (2004)
        773, // Little Miss Sunshine (2006)
        4638, // Hot Fuzz (2007)
        8363, // Superbad (2007)
        391713, // Lady Bird (2017)
        515001, // Jojo Rabbit (2019)
        546554, // Knives Out (2019)
        346698, // Barbie (2023)
        792307, // Poor Things (2023)
        840430, // The Holdovers (2023)

        // Gerilim
        1817, // Phone Booth (2003)
        65754, // The Girl with the Dragon Tattoo (2011)
        567, // Rear Window (1954)
        213, // North by Northwest (1959)
        1213, // The Talented Mr. Ripley (1999)
        11423, // Memories of Murder (2003)
        670, // Oldboy (2003)
        6977, // No Country for Old Men (2007)
        1949, // Zodiac (2007)
        11324, // Shutter Island (2010)
        64690, // Drive (2011)
        146233, // Prisoners (2013)
        210577, // Gone Girl (2014)
        242582, // Nightcrawler (2014)
        244786, // Whiplash (2014)
        273481, // Sicario (2015)
        340666, // Nocturnal Animals (2016)
        496243, // Parasite (2019)
        473033, // Uncut Gems (2019)

        // Bilim kurgu
        62, // 2001: A Space Odyssey (1968)
        782, // Gattaca (1997)
        9693, // Children of Men (2006)
        10681, // WALL·E (2008)
        17654, // District 9 (2009)
        17431, // Moon (2009)
        49047, // Gravity (2013)
        137113, // Edge of Tomorrow (2014)
        264660, // Ex Machina (2015)
        76341, // Mad Max: Fury Road (2015)
        286217, // The Martian (2015)
        329865, // Arrival (2016)
        335984, // Blade Runner 2049 (2017)
        300668, // Annihilation (2018)
        438631, // Dune (2021)
        965150, // Aftersun (2022)
        545611, // Everything Everywhere All at Once (2022)
        693134, // Dune: Part Two (2024)

        // Animasyon
        12477, // Grave of the Fireflies (1988)
        862, // Toy Story (1995)
        2062, // Ratatouille (2007)
        14160, // Up (2009)
        150540, // Inside Out (2015)
        372058, // Your Name. (2016)
        354912, // Coco (2017)
        324857, // Spider-Man: Into the Spider-Verse (2018)

    };

    // Eksik filmleri TMDB'den ekler. Bir filmdeki hata diğerlerini durdurmaz.
    public static async Task EnsureAsync(BetterboxdContext db, MovieImportService importer, ILogger logger)
    {
        var existing = (await db.Movies.Where(m => m.TmdbId != null).Select(m => m.TmdbId!.Value).ToListAsync()).ToHashSet();
        var missing = TmdbIds.Distinct().Where(id => !existing.Contains(id)).ToList();
        if (missing.Count == 0) return;

        logger.LogInformation("Hazır listeler için TMDB'den {Count} film çekiliyor...", missing.Count);
        int added = 0;

        foreach (var id in missing)
        {
            try
            {
                var (result, _) = await importer.AddByTmdbIdAsync(id);
                if (result == TmdbAddResult.Added) added++;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Hazır liste filmi eklenemedi: TMDB {TmdbId}", id);
                db.ChangeTracker.Clear();
            }
        }

        logger.LogInformation("Hazır listeler için {Count} film eklendi.", added);
    }
}
