using ReservationService.Domain.Events;
using ReservationService.Domain.Venues;

namespace ReservationService.Domain.Reservations;

public record ReservationSeatId(Guid Value);

public class ReservationSeat
{
    public ReservationSeat(ReservationSeatId id, Reservation reservation, SeatId seatId, Guid eventId)
    {
        EventId = eventId;
        Id = id;
        Reservation = reservation;
        SeatId = seatId;
        ReservedAt = DateTime.UtcNow;
    }

    // EF Core
    private ReservationSeat()
    {
    }

    public ReservationSeatId Id { get; } = null!;

    public Reservation Reservation { get; private set; } = null!;

    public SeatId SeatId { get; private set; } = null!;

    public Guid EventId { get; private set; }

    public DateTime ReservedAt { get; }
}