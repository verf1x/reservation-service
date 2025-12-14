using ReservationService.Domain.Events;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Seats;

public interface ISeatsRepository
{
    Task<IReadOnlyList<Seat>> GetByIdsAsync(
        IEnumerable<SeatId> seatIds,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Seat>> GeAvailableSeatsAsync(
        VenueId venueId,
        EventId eventId,
        int? rowNumber,
        CancellationToken cancellationToken);
}