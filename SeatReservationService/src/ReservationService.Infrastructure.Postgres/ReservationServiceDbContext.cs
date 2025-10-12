using Microsoft.EntityFrameworkCore;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres;

public class ReservationServiceDbContext : DbContext
{
    private readonly string _connectionString;

    public ReservationServiceDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<Venue> Venues => Set<Venue>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(_connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReservationServiceDbContext).Assembly);
    }
}