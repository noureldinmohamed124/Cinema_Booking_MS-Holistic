using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.Repositories.GenericRepo;

namespace Cinema_Booking_MS___Holistic.Repositories.Interfaces
{
    public interface ITicketRepo : IGenericRepo<Ticket>
    {
        public Task<Ticket?> GetTicketbySeatNumberAsync(string seatNumber);
    }
}
