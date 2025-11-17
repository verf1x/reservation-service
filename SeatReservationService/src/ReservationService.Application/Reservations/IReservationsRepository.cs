using CSharpFunctionalExtensions;
using ReservationService.Domain;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Reservations;

public interface IReservationsRepository
{
    Task<Result<Guid, Error>> AddAsync(Reservation reservation, CancellationToken cancellationToken);

    Task<bool> AnySeatsAlreadyReservedAsync(
        Guid eventId,
        IEnumerable<SeatId> seatIds,
        CancellationToken cancellationToken);

    Task<int> GetReservedSeatsCountAsync(
        Guid eventId,
        CancellationToken cancellationToken);
}