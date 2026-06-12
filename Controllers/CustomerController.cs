using Cinema_Booking_MS___Holistic.Data.Models;
using Cinema_Booking_MS___Holistic.DTOs;
using Cinema_Booking_MS___Holistic.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Booking_MS___Holistic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepo _customerRepo;
        private readonly IMovieRepo _movieRepo;
        private readonly ITicketRepo _ticketRepo;

        public CustomerController(ICustomerRepo customerRepo, IMovieRepo movieRepo, ITicketRepo ticketRepo)
        {
            _customerRepo = customerRepo;
            _movieRepo = movieRepo;
            _ticketRepo = ticketRepo;
        }

        [HttpPost]
        public async Task<IActionResult> AddNewCustomer(CreateCustomerDto dto)
        {

            if (dto == null)
                return BadRequest("Invalid Data");


            var allmovies = await _movieRepo.GetAllAsync();
            var existedMovies = allmovies.Where(m => dto.MoviesIds.Contains(m.Id)).ToList();

            if (existedMovies.Count() <= 0)
                return NotFound("There aren't any movies with the Ids you have entered");


            if (dto.Ticket == null)
                return BadRequest("Must Add ticket info");

            var tic = await _ticketRepo.GetTicketbySeatNumberAsync(dto.Ticket.SeatNumber);

            if (tic != null)
                return BadRequest("This Seat is Taken / Seat Number is Unique");

            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Movies = existedMovies,
                Ticket = new Ticket
                {
                    SeatNumber = dto.Ticket!.SeatNumber,
                    Price = (existedMovies.Count() * 40),
                    ShowTime = dto.Ticket.ShowTime,
                }
            };

            await _customerRepo.CreateAsync(customer);
            await _customerRepo.SaveChangesAsync();

            return Ok("Customer Created Successfully");
        }


        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {

            var custs = await _customerRepo.GetAllCustomersDetailsAsync();

            var customers = custs.Select(c => new
            {
                c.Id,
                c.Name,
                c.Email,
                Movies = c.Movies.Select(m => new
                {
                    m.Title,
                    m.Duration
                }).ToList(),
                Ticket = new
                {
                    c.Ticket!.Id,
                    c.Ticket.SeatNumber,
                    c.Ticket.ShowTime
                }
            }).ToList();


            return Ok(customers);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, CreateCustomerDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            var customer = await _customerRepo.GetCustomerDetailsByIdAsync(id);


            if (customer == null)
                return NotFound($"Customer With Id {id} doesn't exist");

            customer.Name = dto.Name;
            customer.Email = dto.Email;


            // Update the movies (optional)
            if (dto.MoviesIds.Count() > 0)
            {
                var allmovies = await _movieRepo.GetAllAsync();
                var existedMovies = allmovies.Where(m => dto.MoviesIds.Contains(m.Id)).ToList();

                if (existedMovies.Count() <= 0)
                    return NotFound("There aren't any movies with the Ids you have entered");

                customer.Movies = existedMovies;
            }
            
            

            // Update the Customer Ticket (optional)
            if (dto.Ticket != null)
            {
                var tic = await _ticketRepo.GetTicketbySeatNumberAsync(dto.Ticket.SeatNumber);

                if (tic != null)
                    return BadRequest("This Seat is Taken / Seat Number is Unique");


                customer.Ticket.SeatNumber = dto.Ticket.SeatNumber;

            }
            

            _customerRepo.Update(customer);
            await _customerRepo.SaveChangesAsync();

            return Ok("Customer Created Successfully");

        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);

            if (customer == null)
                return NotFound($"Customer with Id {id} doesn't exist");

            _customerRepo.Delete(customer);
            await _customerRepo.SaveChangesAsync();

            return Ok("Customer Deleted successfully");
        }

    }
}
