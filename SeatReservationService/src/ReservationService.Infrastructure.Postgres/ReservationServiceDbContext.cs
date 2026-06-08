using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservationService.Application;
using ReservationService.Domain.Events;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres;

public class ReservationServiceDbContext(string connectionString) : DbContext, IReadDbContext
{
    public DbSet<Venue> Venues => Set<Venue>();
    
    public DbSet<Seat> Seats => Set<Seat>();
    
    public DbSet<Reservation> Reservations => Set<Reservation>();
    
    public DbSet<ReservationSeat> ReservationSeats => Set<ReservationSeat>();
    
    public DbSet<Event> Events => Set<Event>();
    
    public IQueryable<Venue> VenuesRead => Venues.AsNoTracking();
    
    public IQueryable<Seat> SeatsRead => Seats.AsNoTracking();
    
    public IQueryable<Reservation> ReservationsRead => Reservations.AsNoTracking();
    
    public IQueryable<ReservationSeat> ReservationSeatsRead => ReservationSeats.AsNoTracking();
    
    public IQueryable<Event> EventsRead => Events.AsNoTracking();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(connectionString);
        optionsBuilder.EnableDetailedErrors();
        optionsBuilder.EnableSensitiveDataLogging();
        optionsBuilder.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReservationServiceDbContext).Assembly);
    }
}