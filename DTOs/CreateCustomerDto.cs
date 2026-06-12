using Cinema_Booking_MS___Holistic.Data.Models;

namespace Cinema_Booking_MS___Holistic.DTOs
{
    public class CreateCustomerDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<int> MoviesIds { get; set; } = new List<int>();

        public CustomerTicketDto? Ticket { get; set; }
    }

    public class CustomerTicketDto
    {
        public string SeatNumber { get; set; } = string.Empty;
        public DateTime ShowTime { get; set; } = DateTime.Now;
    }
}
