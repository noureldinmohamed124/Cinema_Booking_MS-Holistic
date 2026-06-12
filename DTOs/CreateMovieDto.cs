using Cinema_Booking_MS___Holistic.Data.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema_Booking_MS___Holistic.DTOs
{
    public class CreateMovieDto
    {
        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public int Duration { get; set; }
        public int HallId { get; set; }
    }
}
