using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.Repositories.GenericRepo;

namespace Cinema_Booking_MS___Holistic.Repositories.Interfaces
{
    public interface IMovieRepo : IGenericRepo<Movie>
    {
        public Task<Movie?> GetMovieDetailsById(int id);
    }
}
