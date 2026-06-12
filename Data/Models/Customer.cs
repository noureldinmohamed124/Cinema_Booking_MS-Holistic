using System.ComponentModel.DataAnnotations;

namespace Cinema_Booking_MS___Holistic.Data.Models
{
    public class Customer
    {
        [Key]
        public int Id {  get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public Ticket? Ticket { get; set; }

        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
