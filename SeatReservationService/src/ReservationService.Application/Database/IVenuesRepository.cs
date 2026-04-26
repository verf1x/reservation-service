using CSharpFunctionalExtensions;
using ReservationService.Domain;
using ReservationService.Domain.ValueObjects;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Database;

public interface IVenuesRepository
{
    Task<Result<Venue, Error>> GetById(VenueId id, CancellationToken cancellationToken);
    
    Task<Result<Guid, Error>> AddAsync(Venue venue, CancellationToken cancellationToken);

    Task<Result<Guid, Error>> UpdateVenueNameAsync(
        VenueId venueId,
        VenueName venueName,
        CancellationToken cancellationToken);
    
    Task<UnitResult<Error>> AddSeatsToVenueAsync(IEnumerable<Seat> seats, CancellationToken cancellationToken);

    Task<UnitResult<Error>> DeleteSeatsByVenueAsync(VenueId venueId, CancellationToken cancellationToken);
    
    Task Save();
}