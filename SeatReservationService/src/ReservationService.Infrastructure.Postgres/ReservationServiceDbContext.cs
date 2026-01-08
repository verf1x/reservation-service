using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservationService.Application;
using ReservationService.Domain.Events;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres;

public class ReservationServiceDbContext : DbContext, IReadDbContext
{
    private readonly string _connectionString;

    public ReservationServiceDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<Venue> Venues => Set<Venue>();
    
    public IQueryable<Venue> VenuesRead => Venues.AsNoTracking();

    public DbSet<Seat> Seats => Set<Seat>();
    
    public IQueryable<Seat> SeatsRead => Seats.AsNoTracking();
    
    public DbSet<Reservation> Reservations => Set<Reservation>();
    
    public IQueryable<Reservation> ReservationsRead => Reservations.AsNoTracking();

    public DbSet<ReservationSeat> ReservationSeats => Set<ReservationSeat>();

    public IQueryable<ReservationSeat> ReservationSeatsRead => ReservationSeats.AsNoTracking();

    public DbSet<Event> Events => Set<Event>();
    
    public IQueryable<Event> EventsRead => Events.AsNoTracking();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(_connectionString);
        optionsBuilder.EnableDetailedErrors();
        optionsBuilder.EnableSensitiveDataLogging();
        optionsBuilder.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReservationServiceDbContext).Assembly);
    }
}