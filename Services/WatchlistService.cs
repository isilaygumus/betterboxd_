using betterboxd_web.Data;

namespace betterboxd_web.Services
{
    public class WatchlistService
    {
        private readonly BetterboxdContext _context;
        
        public WatchlistService(BetterboxdContext context)
        {
            _context = context;
        }
    }
}
