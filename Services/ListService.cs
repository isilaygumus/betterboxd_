using betterboxd_web.Data;

namespace betterboxd_web.Services
{
    public class ListService
    {
        private readonly BetterboxdContext _context;

        public ListService(BetterboxdContext context)
        {
            _context = context;
        }
    }
}
