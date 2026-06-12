using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema_Booking_MS___Holistic.Data.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime ShowTime { get; set; } = DateTime.Now;


        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; } = null!;
        
    }
}
