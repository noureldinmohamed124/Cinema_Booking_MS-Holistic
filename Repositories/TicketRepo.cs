using Cinema_Booking_MS___Holistic.Data;
using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.Repositories.GenericRepo;
using Cinema_Booking_MS___Holistic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Booking_MS___Holistic.Repositories
{
    public class TicketRepo : GenericRepo<Ticket>, ITicketRepo
    {
        public TicketRepo(CinemaDbContext context) : base(context)
        {
        }

        public async Task<Ticket?> GetTicketbySeatNumberAsync(string seatNumber)
        {
            return await _context.Tickets.FirstOrDefaultAsync(t => t.SeatNumber == seatNumber);
        }
    }
}
