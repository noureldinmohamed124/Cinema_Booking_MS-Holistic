using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema_Booking_MS___Holistic.Data.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Duration { get; set; }

        public int HallId { get; set; }
        [ForeignKey("HallId")]
        public Hall Hall { get; set; } = null!;

        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
