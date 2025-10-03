namespace ReservationService.Domain.Reservations;

public class Reservation
{
	private readonly List<ReservationSeat> _reservedSeats;

	public Reservation(Guid id, Guid eventId, Guid userId, IEnumerable<Guid> seatIds)
	{
		Id = id;
		EventId = eventId;
		UserId = userId;
		Status = ReservationStatus.Pending;
		CreatedAt = DateTime.UtcNow;

		var reservedSeats = seatIds
		  .Select(seatId => new ReservationSeat(Guid.NewGuid(), this, seatId))
		  .ToList();

		_reservedSeats = reservedSeats;
	}

	public Guid Id { get; private set; }

	public Guid EventId { get; private set; }

	public Guid UserId { get; private set; }

	public ReservationStatus Status { get; private set; }

	public DateTime CreatedAt { get; private set; }

	public IReadOnlyList<ReservationSeat> Seats => _reservedSeats.AsReadOnly();
}