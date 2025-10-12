using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using ReservationService.Application.Database;
using ReservationService.Domain;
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
}