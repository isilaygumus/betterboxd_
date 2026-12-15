using betterboxd_web.Data;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Helpers;

public static class RatingHelper
{
    // Bir filmin puanını yorumların ortalamasına çeker.
    // Yorum yoksa (ör. son yorum silindiyse) temel puana (TMDB ya da admin puanı) döner.
    // Yorum ekledikten/sildikten ve SaveChanges'tan SONRA çağrılır.
    public static async Task UpdateMovieRatingAsync(BetterboxdContext context, int movieId)
    {
        var movie = await context.Movies.FindAsync(movieId);
        if (movie is null) return;

        var ratings = await context.Reviews
            .Where(r => r.MovieId == movieId)
            .Select(r => r.Rating)
            .ToListAsync();

        movie.Rating = ratings.Count == 0
            ? movie.BaseRating
            : Math.Round(ratings.Average(), 1, MidpointRounding.AwayFromZero);
        await context.SaveChangesAsync();
    }
}