using betterboxd_web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Net.WebRequestMethods;

namespace betterboxd_web.Data;

public class BetterboxdContext : IdentityDbContext<IdentityUser>
{
    //internal readonly object Movies;

    public BetterboxdContext(DbContextOptions<BetterboxdContext> options) : base(options) { }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<WatchlistItem> WatchlistItems { get; set; }
    public DbSet<FavoriteMovie> FavoriteMovies { get; set; }
    public DbSet<WatchedMovie> WatchedMovies { get; set; }
    public DbSet<MovieList> Lists { get; set; }
    public DbSet<ListMovie> ListMovies { get; set; }
    public DbSet<UserPhoto> UserPhotos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); 


        modelBuilder.Entity<IdentityUser>().ToTable("Users");
        // Aynı TMDB filmi iki kez eklenemesin (TmdbId boş olan filmler serbest)
        modelBuilder.Entity<Movie>().HasIndex(m => m.TmdbId).IsUnique();

        modelBuilder.Entity<Review>().Property(r => r.Rating).HasPrecision(2, 1);

        // Aynı film bir kullanıcının izleme listesine iki kez eklenemesin
        modelBuilder.Entity<WatchlistItem>(e =>
        {
            e.HasIndex(w => new { w.UserId, w.MovieId }).IsUnique();
            e.HasOne(w => w.User).WithMany().HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(w => w.Movie).WithMany().HasForeignKey(w => w.MovieId).OnDelete(DeleteBehavior.Cascade);

        });

        // Aynı film bir kullanıcının favorilerine iki kez eklenemesin
        modelBuilder.Entity<FavoriteMovie>(e =>
        {
            e.HasIndex(f => new { f.UserId, f.MovieId }).IsUnique();
            e.HasOne(f => f.User).WithMany().HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(f => f.Movie).WithMany().HasForeignKey(f => f.MovieId).OnDelete(DeleteBehavior.Cascade);
        });

        // Aynı film bir kullanıcı için bir kez "izlendi" olarak işaretlenir
        modelBuilder.Entity<WatchedMovie>(e =>
        {
            e.HasIndex(w => new { w.UserId, w.MovieId }).IsUnique();
            e.HasOne(w => w.User).WithMany().HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(w => w.Movie).WithMany().HasForeignKey(w => w.MovieId).OnDelete(DeleteBehavior.Cascade);
        });
        // Bir kullanıcı aynı filme birden fazla yorum yazabilir(indeks benzersiz değil)
        modelBuilder.Entity<Review>(e =>
        {
            e.HasIndex(r => new { r.UserId, r.MovieId });
            e.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Movie).WithMany().HasForeignKey(r => r.MovieId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserPhoto>()
            .HasOne(p => p.User).WithOne().HasForeignKey<UserPhoto>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MovieList>()
            .HasOne(l => l.User).WithMany().HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ListMovie>(e =>
        {
            e.HasKey(lm => new { lm.MovieListId, lm.MovieId });
            e.HasOne(lm => lm.MovieList).WithMany(l => l.ListMovies).HasForeignKey(lm => lm.MovieListId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(lm => lm.Movie).WithMany().HasForeignKey(lm => lm.MovieId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ListMovie>(e =>
        {
            e.HasKey(lm => new { lm.MovieListId, lm.MovieId });
            e.HasOne(lm => lm.MovieList).WithMany(l => l.ListMovies).HasForeignKey(lm => lm.MovieListId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(lm => lm.Movie).WithMany().HasForeignKey(lm => lm.MovieId).OnDelete(DeleteBehavior.Cascade);
        });

    }
}
