using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservationService.Application.Database;
using ReservationService.Domain;
using ReservationService.Domain.ValueObjects;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres.Repositories;

public class EfCoreVenuesRepository : IVenuesRepository
{
    private readonly ReservationServiceDbContext _dbContext;
    private readonly ILogger<EfCoreVenuesRepository> _logger;

    public EfCoreVenuesRepository(
        ReservationServiceDbContext dbContext,
        ILogger<EfCoreVenuesRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<Venue, Error>> GetById(VenueId id, CancellationToken cancellationToken)
    {
        var venue = await _dbContext.Venues
            .Include(v => v.Seats)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
        if (venue is null)
        {
            return Error.NotFound("venue.not.found", "Venue not found");
        }
        
        return venue;
    }

    public async Task<Result<Guid, Error>> AddAsync(Venue venue, CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.Venues.AddAsync(venue, cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return venue.Id.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add venue with ID {VenueId}", venue.Id.Value);

            return Error.Failure(
                "value.insert",
                "An error occurred while adding the venue to the database.");
        }
    }

    public async Task<Result<Guid, Error>> UpdateVenueNameAsync(VenueId venueId, VenueName venueName,
        CancellationToken cancellationToken)
    {
        await _dbContext.Venues
            .Where(v => v.Id == venueId)
            .ExecuteUpdateAsync(setter => setter.SetProperty(v => v.Name.Name, venueName.Name), cancellationToken);

        return venueId.Value;
    }

    public async Task<UnitResult<Error>> AddSeatsToVenueAsync(IEnumerable<Seat> seats, CancellationToken cancellationToken)
    {
        await _dbContext.Seats.AddRangeAsync(seats, cancellationToken);

        return UnitResult.Success<Error>();
    }

    public async Task<UnitResult<Error>> DeleteSeatsByVenueAsync(VenueId venueId, CancellationToken cancellationToken)
    {
        await _dbContext.Seats
            .Where(s => s.Venue.Id == venueId)
            .ExecuteDeleteAsync(cancellationToken);

        return UnitResult.Success<Error>();
    }
    
    public async Task Save()
    {
        await _dbContext.SaveChangesAsync();
    }
}