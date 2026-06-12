using System.ComponentModel.DataAnnotations;

namespace Cinema_Booking_MS___Holistic.DTOs
{
    public class CreateHallDto
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [Required]
        public int Capacity { get; set; }
    }
}
