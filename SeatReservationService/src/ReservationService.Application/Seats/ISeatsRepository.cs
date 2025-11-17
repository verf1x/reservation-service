using ReservationService.Domain.Venues;

namespace ReservationService.Application.Seats;

public interface ISeatsRepository
{
    Task<IReadOnlyList<Seat>> GetByIdsAsync(
        IEnumerable<SeatId> seatIds,
        CancellationToken cancellationToken);
}