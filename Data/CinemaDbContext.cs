using Cinema_Booking_MS___Holistic.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Booking_MS___Holistic.Data
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions options) : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Ticket)
                .WithOne(t => t.Customer)
                .HasForeignKey<Ticket>(t => t.CustomerId);

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Movies)
                .WithMany(m => m.Customers);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Hall)
                .WithMany(h => h.Movies)
                .HasForeignKey(m => m.HallId);


            modelBuilder.Entity<Hall>().HasData(
                new Hall { Id = 1, Name = "Hall1", Capacity = 20 },    
                new Hall { Id = 2, Name = "Hall2", Capacity = 30 },    
                new Hall { Id = 3, Name = "Hall3", Capacity = 40 }    
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Ahmed", Email = "ahmed@gmail.com" },    
                new Customer { Id = 2, Name = "Mohamed", Email = "mohamed@gmail.com" },    
                new Customer { Id = 3, Name = "Omar", Email = "omar@gmail.com" },    
                new Customer { Id = 4, Name = "Seif", Email = "seif@gmail.com" }
            );

            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Title = "Avengers", Duration = 30, HallId = 1 },
                new Movie { Id = 2, Title = "John Wick", Duration = 30, HallId = 1 },
                new Movie { Id = 3, Title = "Avengers: End Game", Duration = 30, HallId = 2 },
                new Movie { Id = 4, Title = "Iron Man", Duration = 30, HallId = 2 },
                new Movie { Id = 5, Title = "Train", Duration = 30, HallId = 3 },
                new Movie { Id = 6, Title = "Batman", Duration = 30, HallId = 3 }
            );

            modelBuilder.Entity<Ticket>().HasData(
                new Ticket { Id = 1, SeatNumber = "SN-1", Price = 50, ShowTime = new DateTime(2023, 4, 1), CustomerId = 1 },
                new Ticket { Id = 2, SeatNumber = "SN-2", Price = 80, ShowTime = new DateTime(2023, 5, 1), CustomerId = 2 },
                new Ticket { Id = 3, SeatNumber = "SN-3", Price = 40, ShowTime = new DateTime(2023, 5, 1), CustomerId = 3 },
                new Ticket { Id = 4, SeatNumber = "SN-4", Price = 90, ShowTime = new DateTime(2023, 3, 1), CustomerId = 4 }
            );

        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Hall> Halls { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        

        
    }
}
