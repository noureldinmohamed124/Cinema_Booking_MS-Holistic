using System.ComponentModel.DataAnnotations;

namespace Cinema_Booking_MS___Holistic.Data.Models
{
    public class Hall
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }

        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
