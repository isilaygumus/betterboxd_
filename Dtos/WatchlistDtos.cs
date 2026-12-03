namespace betterboxd_web.Dtos
{
    public class WatchlistItemDtos
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = null!;
        public int Year { get; set; }
        public decimal Rating { get; set; }
        public string? PosterUrl { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
