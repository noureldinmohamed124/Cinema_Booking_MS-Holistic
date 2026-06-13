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

            Customer customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
            };


            // The Customer Want to Select Movies (1, 5)
            if (dto.MoviesIds.Count() > 0)
            {
                var allMovies = await _movieRepo.GetAllAsync();
                var existedMovies = allMovies.Where(m => dto.MoviesIds.Contains(m.Id)).ToList();


                if (existedMovies.Count() == 0)
                    return BadRequest("There aren't any movies with the Ids you have entered");

                customer.Movies = existedMovies;

                if (dto.Ticket == null)
                    return BadRequest("You Must create a ticket to book a movie");

                var tick = await _ticketRepo.GetTicketbySeatNumberAsync(dto.Ticket.SeatNumber);

                if (tick != null)
                    return BadRequest("This Seat is Taken / Seat Number Must be Unique");

                var ticket = new Ticket
                {
                    SeatNumber = dto.Ticket.SeatNumber,
                    ShowTime = dto.Ticket.ShowTime,
                    Price = 50
                };

                customer.Ticket = ticket;
            }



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
                Movies = c.Movies.Any() ? c.Movies.Select(m => new
                {
                    m.Title,
                    m.Duration
                }).ToList() : null,
                Ticket = c.Ticket != null ? new
                {
                    c.Ticket!.Id,
                    c.Ticket.SeatNumber,
                    c.Ticket.ShowTime
                } : null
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

            if (dto.MoviesIds.Any())
            {
                var allMovies = await _movieRepo.GetAllAsync();
                var existedMovies = allMovies.Where(m => dto.MoviesIds.Contains(m.Id)).ToList();


                if (existedMovies.Count() == 0)
                    return BadRequest("There aren't any movies with the Ids you have entered");

                customer.Movies = existedMovies;
            }

            if (dto.Ticket != null)
            {

                var tick = await _ticketRepo.GetTicketbySeatNumberAsync(dto.Ticket.SeatNumber);

                if (tick != null)
                    return BadRequest("This Seat is Taken / Seat Number Must be Unique");

                var newTicket = new Ticket
                {
                    SeatNumber = dto.Ticket.SeatNumber,
                    ShowTime = dto.Ticket.ShowTime,
                    Price = 50
                };

                customer.Ticket = newTicket;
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
