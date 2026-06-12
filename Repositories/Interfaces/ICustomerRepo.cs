using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.Repositories.GenericRepo;

namespace Cinema_Booking_MS___Holistic.Repositories.Interfaces
{
    public interface ICustomerRepo : IGenericRepo<Customer>
    {
        public Task<IEnumerable<Customer>> GetAllCustomersDetailsAsync();
        public Task<Customer?> GetCustomerDetailsByIdAsync(int id);
    }
}
