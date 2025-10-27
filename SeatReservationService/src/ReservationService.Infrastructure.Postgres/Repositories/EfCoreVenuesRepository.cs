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

    public async Task<Result<Venue, Error>> GetByIdAsync(VenueId venueId, CancellationToken cancellationToken)
    {
        var venue = await _dbContext.Venues
            .FirstOrDefaultAsync(v => v.Id == venueId, cancellationToken);

        if (venue == null)
        {
            return Error.NotFound(
                "venue.not.found",
                $"Venue with ID {venueId.Value} was not found.");
        }

        return venue;
    }
    
    public async Task<Result<Venue, Error>> GetByIdWithSeatsAsync(VenueId venueId, CancellationToken cancellationToken)
    {
        var venue = await _dbContext.Venues
            .Include(v => v.Seats)
            .FirstOrDefaultAsync(v => v.Id == venueId, cancellationToken);

        if (venue == null)
        {
            return Error.NotFound(
                "venue.not.found",
                $"Venue with ID {venueId.Value} was not found.");
        }

        return venue;
    }

    public async Task<IReadOnlyList<Venue>> GetByPrefixAsync(string prefix, CancellationToken cancellationToken)
    {
        var venues = await _dbContext.Venues
            .Where(v => v.Name.Prefix.StartsWith(prefix))
            .ToListAsync(cancellationToken);

        return venues;
    }

    public async Task UpdateAsync(Venue venue, CancellationToken cancellationToken)
    {
        _dbContext.Venues.Update(venue);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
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
                "venue.insert",
                "An error occurred while adding the venue to the database.");
        }
    }

    public async Task<Result<Guid, Error>> UpdateVenueNameAsync(VenueId venueId, VenueName venueName,
        CancellationToken cancellationToken)
    {
        await _dbContext.Venues
            .Where(v => v.Id == venueId)
            .ExecuteUpdateAsync(
                setter => setter
                    .SetProperty(v => v.Name.Name, venueName.Name)
                    .SetProperty(v => v.SeatsLimit, 100),
                cancellationToken);

        return venueId.Value;
    }

    public async Task<UnitResult<Error>> UpdateVenueNameByPrefixAsync(
        string prefix,
        VenueName venueName,
        CancellationToken cancellationToken)
    {
        await _dbContext.Venues
            .Where(v => v.Name.Prefix.StartsWith(prefix))
            .ExecuteUpdateAsync(
                setter => setter
                    .SetProperty(v => v.Name.Name, venueName.Name)
                    .SetProperty(v => v.SeatsLimit, 100),
                cancellationToken);

        return UnitResult.Success<Error>();
    }

    public async Task<UnitResult<Error>> DeleteSeatsByVenueIdAsync(
        VenueId venueId,
        CancellationToken cancellationToken)
    {
        await _dbContext.Seats
            .Where(s => s.Venue.Id == venueId)
            .ExecuteDeleteAsync(cancellationToken);

        return UnitResult.Success<Error>();
    }

    public async Task<UnitResult<Error>> AddSeatsAsync(IEnumerable<Seat> seats, CancellationToken cancellationToken)
    {
        await _dbContext.Seats.AddRangeAsync(seats, cancellationToken);

        return UnitResult.Success<Error>();
    }
}