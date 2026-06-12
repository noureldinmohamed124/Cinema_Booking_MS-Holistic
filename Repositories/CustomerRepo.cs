using Cinema_Booking_MS___Holistic.Data;
using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.Repositories.GenericRepo;
using Cinema_Booking_MS___Holistic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Booking_MS___Holistic.Repositories
{
    public class CustomerRepo : GenericRepo<Customer>, ICustomerRepo
    {
        public CustomerRepo(CinemaDbContext context) : base(context) { }

        public async Task<IEnumerable<Customer>> GetAllCustomersDetailsAsync()
        {
            return await _context.Customers
                .Include(c => c.Movies)
                .Include(c => c.Ticket)
                .ToListAsync();

        }

        public async Task<Customer?> GetCustomerDetailsByIdAsync(int id)
        {
            return await _context.Customers
                .Include(c => c.Movies)
                .Include(c => c.Ticket)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
