using ReservationService.Domain.Venues;

namespace ReservationService.Domain.Reservations;

public record ReservationId(Guid Value);

public class Reservation
{
	private readonly List<ReservationSeat> _reservedSeats = [];

	public Reservation(ReservationId id, Guid eventId, Guid userId, IEnumerable<Guid> seatIds)
	{
		Id = id;
		EventId = eventId;
		UserId = userId;
		Status = ReservationStatus.Pending;
		CreatedAt = DateTime.UtcNow;

		var reservedSeats = seatIds
		  .Select(seatId => new ReservationSeat(new ReservationSeatId(Guid.NewGuid()), this, new SeatId(seatId)))
		  .ToList();

		_reservedSeats = reservedSeats;
	}

	// EF Core
	private Reservation()
	{
	}

	public ReservationId Id { get; private set; } = null!;

	public Guid EventId { get; private set; }

	public Guid UserId { get; private set; }

	public ReservationStatus Status { get; private set; }

	public DateTime CreatedAt { get; private set; }

	public IReadOnlyList<ReservationSeat> Seats => _reservedSeats.AsReadOnly();
}