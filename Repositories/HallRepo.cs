using Cinema_Booking_MS___Holistic.Data;
using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.Repositories.GenericRepo;
using Cinema_Booking_MS___Holistic.Repositories.Interfaces;

namespace Cinema_Booking_MS___Holistic.Repositories
{
    public class HallRepo : GenericRepo<Hall>, IHallRepo
    {
        public HallRepo(CinemaDbContext context) : base(context)
        {
        }
    }
}
