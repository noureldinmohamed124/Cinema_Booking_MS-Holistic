using Cinema_Booking_MS___Holistic.Data;
using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.Repositories.GenericRepo;
using Cinema_Booking_MS___Holistic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Booking_MS___Holistic.Repositories
{
    public class MovieRepo : GenericRepo<Movie>, IMovieRepo
    {
        public MovieRepo(CinemaDbContext context) : base(context) { }

        public async Task<Movie?> GetMovieDetailsById(int id)
        {
            return await _context.Movies
                .Include(m => m.Hall)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
