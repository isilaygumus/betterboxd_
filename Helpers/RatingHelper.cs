using betterboxd_web.Data;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Helpers;

public static class RatingHelper
{
    // Bir filmin puanını yorumların ortalamasına çeker.
    // Yorum yoksa mevcut puan (TMDB puanı) olduğu gibi kalır.
    // Yorum ekledikten/sildikten ve SaveChanges'tan SONRA çağrılır.
    public static async Task UpdateMovieRatingAsync(BetterboxdContext context, int movieId)
    {
        var ratings = await context.Reviews
            .Where(r => r.MovieId == movieId)
            .Select(r => r.Rating)
            .ToListAsync();

        if (ratings.Count == 0) return;

        var movie = await context.Movies.FindAsync(movieId);
        if (movie is null) return;

        movie.Rating = Math.Round(ratings.Average(), 1, MidpointRounding.AwayFromZero);
        await context.SaveChangesAsync();
    }
}