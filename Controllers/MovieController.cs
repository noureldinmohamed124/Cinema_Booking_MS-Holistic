using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.DTOs;
using Cinema_Booking_MS___Holistic.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Booking_MS___Holistic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieRepo _movieRepo;
        private readonly IHallRepo _hallRepo;

        public MovieController(IMovieRepo movieRepo, IHallRepo hallRepo)
        {
            _movieRepo = movieRepo;
            _hallRepo = hallRepo;
        }

        [HttpPost]
        public async Task<IActionResult> AddNewMovie(CreateMovieDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            var hall = await _hallRepo.GetByIdAsync(dto.HallId);

            if (hall == null)
                return NotFound($"Hall with Id {dto.HallId} doesn't exist");

            var movie = new Movie
            {
                Title = dto.Title,
                Duration = dto.Duration,
                HallId = dto.HallId,
            };

            await _movieRepo.CreateAsync(movie);
            await _movieRepo.SaveChangesAsync();

            return Ok("Movie Added Successfully");
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetSpecificMovie(int id)
        {
            var mov = await _movieRepo.GetMovieDetailsById(id);

            if (mov == null)
                return NotFound($"Movie with Id {id} doens't exist");

            var movie = new
            {
                mov.Id,
                mov.Title,
                mov.Duration,
                Hall = mov.Hall.Name
            };

            return Ok(movie);
        }
    }
}
