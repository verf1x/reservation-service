using CSharpFunctionalExtensions;
using ReservationService.Domain;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Database;

public interface IVenuesRepository
{
    Task<Result<Guid, Error>> AddAsync(Venue venue, CancellationToken cancellationToken);
}
