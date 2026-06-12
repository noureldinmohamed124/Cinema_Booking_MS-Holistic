using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.DTOs;
using Cinema_Booking_MS___Holistic.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Booking_MS___Holistic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HallController : ControllerBase
    {

        private readonly IHallRepo _hallRepo;

        public HallController(IHallRepo hallRepo)
        {
            _hallRepo = hallRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateHall(CreateHallDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            var hall = new Hall
            {
                Name = dto.Name,
                Capacity = dto.Capacity
            };

            await _hallRepo.CreateAsync(hall);
            await _hallRepo.SaveChangesAsync();

            return Ok("Hall Created Successfully");
        }
    }
}
