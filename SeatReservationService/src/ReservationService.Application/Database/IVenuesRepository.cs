using CSharpFunctionalExtensions;
using ReservationService.Domain;
using ReservationService.Domain.ValueObjects;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Database;

public interface IVenuesRepository
{
    Task<Result<Venue, Error>> GetByIdAsync(VenueId venueId, CancellationToken cancellationToken);

    Task<Result<Venue, Error>> GetByIdWithSeatsAsync(VenueId venueId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Venue>> GetByPrefixAsync(string prefix, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    // Task UpdateAsync(Venue venue, CancellationToken cancellationToken);
    
    Task<Result<Guid, Error>> AddAsync(Venue venue, CancellationToken cancellationToken);

    Task<Result<Guid, Error>> UpdateVenueNameAsync(
        VenueId venueId,
        VenueName venueName,
        CancellationToken cancellationToken);

    Task<UnitResult<Error>> UpdateVenueNameByPrefixAsync(
        string prefix,
        VenueName venueName,
        CancellationToken cancellationToken);

    Task<UnitResult<Error>> DeleteSeatsByVenueIdAsync(
        VenueId venueId,
        CancellationToken cancellationToken);
    
    Task<UnitResult<Error>> AddSeatsAsync(IEnumerable<Seat> seats, CancellationToken cancellationToken);
}